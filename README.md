# Cinema Management System

A C# console application that models movie discovery, hall scheduling, and ticket reservations in memory.

**Can seat 5 be booked and available at the same time?** In this system, yes. A physical seat belongs to a hall. Its availability belongs to a particular screening. That distinction drives the design of the seating model, the booking workflow, and the way objects are shared across schedules.

[Demo video](./صور%20المشروع%20والشرح/1.mp4) · [Run locally](#run-locally) · [Architecture](#architecture) · [Data structures](#data-structures-and-costs) · [Source code](./Cinima/Program.cs)

## Try the demo

The simulation creates three halls with different row lengths, ten movies, and a schedule spanning two days. It attempts conflicting screenings, simulates customer bookings, and tests a sold-out showtime before handing control to you.

1. Type `Bat` to find *Batman*, *Batman Begins*, and *Batman Returns*.
2. Use **↑** and **↓** to highlight *Batman Returns*, then press **Enter**.
3. Compare the two screenings in Hall 1. Choose a date and time with the arrow keys.
4. Review the seat map and confirm with **Y**. The system assigns the first available seat.

Use **Backspace** to refine a search and **Esc** to leave a selection menu.

<details>
<summary>View all four screenshots</summary>

![Cinema console demo, capture 1](./صور%20المشروع%20والشرح/1.png)

![Cinema console demo, capture 2](./صور%20المشروع%20والشرح/2.png)

![Cinema console demo, capture 3](./صور%20المشروع%20والشرح/3.png)

![Cinema console demo, capture 4](./صور%20المشروع%20والشرح/4.png)

</details>

## Run locally

Use a .NET SDK compatible with the target framework in [Cinima.csproj](./Cinima/Cinima.csproj). Run the application in an interactive terminal that supports cursor positioning and keyboard input.

```bash
git clone https://github.com/AhmedJamalAlsageer1/CinemaManagementSystem.git
cd CinemaManagementSystem
dotnet run --project Cinima/Cinima.csproj
```

Alternatively, open [Cinima.sln](./Cinima.sln) in Visual Studio and run the console project. All sample data is created at startup. Restarting the application resets the simulation.

## Architecture

The project uses a single executable. Its classes are grouped by responsibility within [Program.cs](./Cinima/Program.cs). The console calls `clsCinemaManager`, a façade that coordinates four specialized managers.

```mermaid
flowchart TD
    UI["Console · Main and clsCinemaInput"] --> C["clsCinemaManager"]
    UI --> P["clsCinemaPrinter"]
    C --> M["clsMovieManager"]
    C --> H["clsHallManager"]
    C --> S["clsShowtimeManager"]
    C --> R["clsReservationManager"]
    M --> T["clsPrefixSearch&lt;T&gt;"]
    H --> Hall["clsHall"]
    S --> HS["clsHallSchedule"]
    HS --> ST["clsShowtime"]
    R --> ST
    ST --> SH["clsShowtimeHall"]
    SH --> Hall
    Hall --> SM["clsSeatManager"]
    SH --> State["clsSeatStateManager"]
    State --> SM
```

| Component | Responsibility |
| --- | --- |
| `clsCinemaManager` | Resolves movie, hall, and showtime IDs before delegating operations. |
| `clsMovieManager` | Maintains the movie catalog and updates the title index when movies are added or removed. |
| `clsHallManager` | Registers halls and manages their identities and names. |
| `clsShowtimeManager` | Coordinates the global showtime index and each hall’s ordered schedule. |
| `clsReservationManager` | Validates booking requests, allocates seats, and records reservations. |
| `clsCinemaInput` and `clsCinemaPrinter` | Handle keyboard navigation and render movies, schedules, seat maps, and receipts. |

### One physical seat, independent booking states

A hall owns its seating layout. A screening holds a reference to that hall through `clsShowtimeHall` and creates its own `clsSeatStateManager`. For each physical seat, the state manager creates a `clsShowtimeSeat` wrapper that points to the original `clsSeat`.

```mermaid
flowchart LR
    A["Showtime 101"] --> B["Seat 5 · Reserved"]
    C["Showtime 111"] --> D["Seat 5 · Available"]
    B --> E["Shared clsSeat · Hall 1 · Seat 5"]
    D --> E
```

The diagram illustrates two possible states. Both wrappers read the same seat ID, row, and column. Each owns its own `IsReserved` flag. Two screenings can therefore sell the same physical seat independently.

The trade-off is explicit. A hall with **500 seats and 100 screenings** has 500 shared physical seat objects and 50,000 showtime seat wrappers. The design shares seat identity and location while paying a per-screening allocation cost for booking state.

### Scheduling around neighboring screenings

Each hall has a `SortedSet<clsShowtime>` ordered by start time. When a new screening is proposed, `clsHallSchedule.IsAvailable` uses `GetViewBetween` to locate its predecessor and successor. Because the existing schedule is conflict-free, these two neighbors are sufficient to validate the proposed interval.

Both conditions must hold when the corresponding neighbor exists.

- The new screening starts at or after the previous screening’s end plus the required break.
- The new screening ends early enough to leave the required break before the next screening starts.

The demo sets a **three-hour break**. In Hall 1, *Batman Returns* starts at 09:00 and runs for 130 minutes. It ends at 11:10, so the earliest next start allowed by that screening is 14:10. A proposed screening must also fit before the following show.

| Attempt in Hall 1 | Expected outcome | Reason |
| --- | --- | --- |
| 112 · Day 1, 09:00 | Rejected | Another screening starts at 09:00. |
| 113 · Day 1, 10:00 | Rejected | The first screening is still running. |
| 114 · Day 1, 12:00 | Rejected | Only 50 minutes have elapsed since the first screening ended. |
| 115 · Day 2, 15:00 | Accepted | The previous screening ended at 11:10 and the required break has elapsed. |

The global dictionary and the hall schedule reference the same showtime object. Looking up a showtime by ID and listing it through its hall expose the same booking state.

### Live search with a generic trie

`clsPrefixSearch<T>` accepts a key selector. The movie manager supplies the rule for extracting a title.

```csharp
_Search = new clsPrefixSearch<clsMovie>(
    _Movies.Values,
    Movie => Movie.Name);
```

Each node maps characters to child nodes and stores matching items at the end of a complete key. A list at the terminal node supports multiple movies with the same title.

For `Batman`, the search first yields the movie stored at that node, then visits its descendants to discover *Batman Begins* and *Batman Returns*. A missing character ends the iterator immediately with `yield break`.

The index normalizes keys with `ToUpperInvariant()`. Removing a movie prunes empty branches while preserving shared prefixes. The iterator yields matches lazily. The console materializes the results into a list so users can move through them by index.

### Reservation workflow

A booking request enters through `Cinema.ReserveSeat(ReservationID, ShowtimeID, PersonID)`. The person ID is optional, so a guest can book without a registered account.

1. Resolve the showtime and reject an invalid or duplicate reservation ID.
2. Reject the request if the screening has ended.
3. Find the first available seat and attempt to reserve it for that screening.
4. Record the reservation with the showtime ID, seat ID, ticket price, booking time, and optional person ID.

The showtime manager also prevents removal of screenings with reserved seats.

## Data structures and costs

| Operation | Implementation | Cost |
| --- | --- | --- |
| Find a physical seat by row and column | Jagged array, `clsSeat[][]` | O(1) |
| Find a physical seat by ID | Scan the hall layout | O(S) worst case |
| Find a showtime seat by ID | Dictionary keyed by seat ID | O(1) average |
| Read available or reserved counts | Dictionary count and maintained counter | O(1) |
| Find the first available seat | Lazy scan until a free seat is found | O(S) worst case |
| Find a movie, hall, showtime, or reservation by ID | Dedicated dictionaries | O(1) average |
| Locate a prefix in the trie | One child lookup per character | O(P) average |
| Create seat state for a screening | One wrapper and index entry per seat | O(S) average |
| Filter showtimes by movie or date | Scan the global showtime index | O(N) |

**S** is the number of seats in one hall, **P** is the prefix length, and **N** is the total number of screenings. Prefix lookup excludes the work of traversing the matching subtree and returning results.

## Verify the design in the console

These are reproducible scenarios in `Main`. The expected counts below apply before the interactive booking.

| Scenario | Expected observation |
| --- | --- |
| Independent seat states | Showtimes 101 and 111 both screen *Batman Returns* in Hall 1. The first has 23 booked seats and the second has 5. |
| Sold-out screening | Showtime 103 fills all 26 seats. An additional reservation fails. |
| Uneven row lengths | Hall 1 has rows of 4, 5, 6, 6, and 5 seats. The map shows 26 seats in total. |
| Shared title prefix | Typing `Batman R` narrows the three Batman results to *Batman Returns*. |

## Scope and next steps

This is a single-process, in-memory simulation. The console works directly with domain objects. The façade provides a consistent entry point, although public mutation methods still allow callers to bypass parts of the booking workflow.

A web implementation would need to address three design questions.

- **Concurrent bookings** — How should the database guarantee that only one active reservation can claim a given showtime and seat?
- **Layout changes** — How should a seat taken out of service affect future screenings that already have bookings? Each screening builds its own seat index at creation time.
- **API boundaries** — Which read models should expose availability and ticket details while keeping state changes inside the reservation workflow?

Planned extensions include an ASP.NET Core API, persistent storage, interactive seat selection, and temporary holds during checkout.
