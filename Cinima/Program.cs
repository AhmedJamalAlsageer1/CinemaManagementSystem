using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using System.Threading;

public class Program
{
    public class clsPrefixSearch<T>
    {
        private class clsNode
        {
            public Dictionary<char, clsNode> Children { get; }
                = new();

            public List<T> Items { get; }
                = new();
        }

        private readonly clsNode _Root = new();

        private readonly Func<T, string> _KeySelector;

        public clsPrefixSearch(IEnumerable<T> Items,
                               Func<T, string> KeySelector)
        {
            _KeySelector = KeySelector;

            foreach (T Item in Items)
            {
                Add(Item);
            }
        }

        public void Add(T Item)
        {
            string Key = _KeySelector(Item).ToUpperInvariant();

            clsNode Current = _Root;

            foreach (char Character in Key)
            {
                if (!Current.Children.ContainsKey(Character))
                {
                    Current.Children.Add(
                        Character, new clsNode());
                }

                Current = Current.Children[Character];
            }

            Current.Items.Add(Item);
        }

        public IEnumerable<T> Search(string Prefix)
        {
            clsNode Current = _Root;

            foreach (char Character in Prefix.ToUpperInvariant())
            {
                if (!Current.Children.TryGetValue(
                    Character, out clsNode? Next))
                {
                    yield break;
                }

                Current = Next;
            }

            foreach (T Item in _GetItems(Current))
            {
                yield return Item;
            }
        }

        private IEnumerable<T> _GetItems(clsNode Node)
        {
            foreach (T Item in Node.Items)
            {
                yield return Item;
            }

            foreach (clsNode Child in Node.Children.Values)
            {
                foreach (T Item in _GetItems(Child))
                {
                    yield return Item;
                }
            }
        }

        public bool Remove(T Item)
        {
            string Key = _KeySelector(Item).ToUpperInvariant();

            return _Remove(_Root, Key, 0, Item);
        }


        private bool _Remove(
            clsNode Node,
            string Key,
            int Index,
            T Item)
        {
            if (Index == Key.Length)
            {
                return Node.Items.Remove(Item);
            }

            char Character = Key[Index];

            if (!Node.Children.TryGetValue(
                Character, out clsNode? Child))
            {
                return false;
            }

            bool Removed = _Remove(
                Child,
                Key,
                Index + 1,
                Item);

            if (Removed)
            {
                if (Child.Items.Count == 0 &&
                    Child.Children.Count == 0)
                {
                    Node.Children.Remove(Character);
                }
            }

            return Removed;
        }
    }


    public class clsSeat
    {
        public int SeatID { get; }

        public int RowNumber { get; }

        public int ColumnNumber { get; }

        public clsSeat(int ID, int Row, int Column)
        {
            SeatID = ID;
            RowNumber = Row;
            ColumnNumber = Column;
        }
    }


    public class clsSeatManager
    {
        private clsSeat[][] _Seats;

        public int RowsCount => _Seats.Length;

        public int TotalSeatsCount
        {
            get
            {
                int Total = 0;

                foreach (clsSeat[] Row in _Seats)
                    Total += Row.Length;

                return Total;
            }
        }


        public clsSeatManager(int[] Rows)
        {
            if (Rows == null || Rows.Length == 0)
                throw new ArgumentException("Invalid rows.");

            _Seats = new clsSeat[Rows.Length][];

            int SeatID = 1;

            for (int Row = 0; Row < Rows.Length; Row++)
            {
                if (Rows[Row] <= 0)
                    throw new ArgumentException("Invalid row size.");

                _Seats[Row] = new clsSeat[Rows[Row]];

                for (int Column = 0; Column < Rows[Row]; Column++)
                {
                    _Seats[Row][Column] = new clsSeat(
                        SeatID++, Row, Column);
                }
            }
        }


        private bool _IsValidRow(int Row)
        {
            return Row >= 0 && Row < _Seats.Length;
        }


        public bool ContainsSeat(int Row, int Column)
        {
            return _IsValidRow(Row) &&
                   Column >= 0 &&
                   Column < _Seats[Row].Length;
        }


        public bool ContainsSeat(int SeatID)
        {
            return FindSeat(SeatID) != null;
        }


        public int GetRowSeatsCount(int Row)
        {
            return _IsValidRow(Row) ? _Seats[Row].Length : -1;
        }


        public clsSeat? FindSeat(int Row, int Column)
        {
            return ContainsSeat(Row, Column)
                ? _Seats[Row][Column] : null;
        }


        public clsSeat? FindSeat(int SeatID)
        {
            foreach (clsSeat Seat in GetAllSeats())
            {
                if (Seat.SeatID == SeatID)
                    return Seat;
            }

            return null;
        }


        public IEnumerable<clsSeat> GetAllSeats()
        {
            foreach (clsSeat[] Row in _Seats)
            {
                foreach (clsSeat Seat in Row)
                {
                    yield return Seat;
                }
            }
        }


        public int[] GetRowsLayout()
        {
            int[] Rows = new int[_Seats.Length];

            for (int Row = 0; Row < _Seats.Length; Row++)
            {
                Rows[Row] = _Seats[Row].Length;
            }

            return Rows;
        }
    }

    public class clsHall
    {
        private readonly clsSeatManager _SeatManager;

        public int HallID { get; }

        public string Name { get; private set; }

        public int RowsCount =>
            _SeatManager.RowsCount;

        public int TotalSeatsCount =>
            _SeatManager.TotalSeatsCount;


        public clsHall(int ID, string Name, int[] Rows)
        {
            if (ID <= 0)
                throw new ArgumentOutOfRangeException(nameof(ID));

            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Invalid hall name.");

            HallID = ID;

            this.Name = Name;

            _SeatManager = new clsSeatManager(Rows);
        }


        public bool UpdateName(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
                return false;

            this.Name = Name;

            return true;
        }


        public bool ContainsSeat(int Row, int Column)
        {
            return _SeatManager.ContainsSeat(Row, Column);
        }


        public bool ContainsSeat(int SeatID)
        {
            return _SeatManager.ContainsSeat(SeatID);
        }


        public clsSeat? FindSeat(int Row, int Column)
        {
            return _SeatManager.FindSeat(Row, Column);
        }


        public clsSeat? FindSeat(int SeatID)
        {
            return _SeatManager.FindSeat(SeatID);
        }


        public int GetRowSeatsCount(int Row)
        {
            return _SeatManager.GetRowSeatsCount(Row);
        }


        public IEnumerable<clsSeat> GetAllSeats()
        {
            return _SeatManager.GetAllSeats();
        }


        public int[] GetRowsLayout()
        {
            return _SeatManager.GetRowsLayout();
        }

        internal clsSeatManager GetSeatManager()
        {
            return _SeatManager;
        }
    }

    public class clsHallManager
    {
        private readonly Dictionary<int, clsHall> _Halls;


        public int HallsCount => _Halls.Count;


        public clsHallManager()
        {
            _Halls = new Dictionary<int, clsHall>();
        }


        public bool AddHall(clsHall Hall)
        {
            if (Hall == null)
                return false;

            return _Halls.TryAdd(Hall.HallID, Hall);
        }


        public clsHall? FindHall(int HallID)
        {
            return _Halls.TryGetValue(
                HallID, out clsHall? Hall)
                ? Hall : null;
        }


        public bool ContainsHall(int HallID)
        {
            return _Halls.ContainsKey(HallID);
        }


        public bool RemoveHall(int HallID)
        {
            return _Halls.Remove(HallID);
        }


        public bool UpdateHallName(int HallID, string Name)
        {
            clsHall? Hall = FindHall(HallID);

            if (Hall == null)
                return false;

            return Hall.UpdateName(Name);
        }


        public IEnumerable<clsHall> GetAllHalls()
        {
            foreach (clsHall Hall in _Halls.Values)
            {
                yield return Hall;
            }
        }
    }

    public class clsShowtimeHall
    {
        private readonly clsHall _Hall;

        private readonly clsSeatStateManager _SeatStateManager;


        public int HallID => _Hall.HallID;

        public string Name => _Hall.Name;

        public int RowsCount => _Hall.RowsCount;

        public int TotalSeatsCount =>
            _SeatStateManager.TotalSeatsCount;

        public int AvailableSeatsCount =>
            _SeatStateManager.AvailableSeatsCount;

        public int ReservedSeatsCount =>
            _SeatStateManager.ReservedSeatsCount;


        public clsShowtimeHall(clsHall Hall)
        {
            if (Hall == null)
                throw new ArgumentNullException(nameof(Hall));

            _Hall = Hall;

            _SeatStateManager = new clsSeatStateManager(Hall);
        }


        public bool ContainsSeat(int SeatID)
        {
            return _SeatStateManager.ContainsSeat(SeatID);
        }


        public bool ContainsSeat(int Row, int Column)
        {
            return _SeatStateManager.ContainsSeat(Row, Column);
        }


        public clsShowtimeSeat? FindSeat(int SeatID)
        {
            return _SeatStateManager.FindSeat(SeatID);
        }


        public clsShowtimeSeat? FindSeat(int Row, int Column)
        {
            return _SeatStateManager.FindSeat(Row, Column);
        }


        public bool ReserveSeat(int SeatID)
        {
            return _SeatStateManager.ReserveSeat(SeatID);
        }


        public bool ReserveSeat(int Row, int Column)
        {
            return _SeatStateManager.ReserveSeat(Row, Column);
        }


        public bool CancelReservation(int SeatID)
        {
            return _SeatStateManager.CancelReservation(SeatID);
        }


        public bool CancelReservation(int Row, int Column)
        {
            return _SeatStateManager.CancelReservation(Row, Column);
        }


        public bool? IsSeatReserved(int SeatID)
        {
            return _SeatStateManager.IsSeatReserved(SeatID);
        }


        public bool? IsSeatReserved(int Row, int Column)
        {
            return _SeatStateManager.IsSeatReserved(Row, Column);
        }


        public int? FindFirstAvailableSeatID()
        {
            return _SeatStateManager.FindFirstAvailableSeatID();
        }


        public IEnumerable<clsShowtimeSeat> GetAvailableSeats()
        {
            return _SeatStateManager.GetAvailableSeats();
        }


        public IEnumerable<clsShowtimeSeat> GetReservedSeats()
        {
            return _SeatStateManager.GetReservedSeats();
        }


        public IEnumerable<clsShowtimeSeat> GetAllSeats()
        {
            return _SeatStateManager.GetAllSeats();
        }


        public int GetRowSeatsCount(int Row)
        {
            return _Hall.GetRowSeatsCount(Row);
        }
    }


    public class clsShowtimeSeat
    {
        public clsSeat Seat { get; }

        public int SeatID => Seat.SeatID;

        public int RowNumber => Seat.RowNumber;

        public int ColumnNumber => Seat.ColumnNumber;

        public bool IsReserved { get; private set; }


        public clsShowtimeSeat(clsSeat Seat)
        {
            this.Seat = Seat;

            IsReserved = false;
        }


        public bool Reserve()
        {
            if (IsReserved)
                return false;

            IsReserved = true;

            return true;
        }


        public bool CancelReservation()
        {
            if (!IsReserved)
                return false;

            IsReserved = false;

            return true;
        }
    }


    public class clsSeatStateManager
    {
        private readonly clsSeatManager _SeatManager;

        private readonly Dictionary<int, clsShowtimeSeat> _Seats;

        private int _ReservedSeatsCount;


        public int TotalSeatsCount => _Seats.Count;

        public int ReservedSeatsCount => _ReservedSeatsCount;

        public int AvailableSeatsCount =>
            TotalSeatsCount - ReservedSeatsCount;


        public clsSeatStateManager(clsHall Hall)
        {
            if (Hall == null)
                throw new ArgumentNullException(nameof(Hall));

            _SeatManager = Hall.GetSeatManager();

            _Seats = new Dictionary<int, clsShowtimeSeat>();

            _ReservedSeatsCount = 0;

            foreach (clsSeat Seat in _SeatManager.GetAllSeats())
            {
                _Seats.Add(
                    Seat.SeatID,
                    new clsShowtimeSeat(Seat));
            }
        }


        public clsShowtimeSeat? FindSeat(int SeatID)
        {
            if (_Seats.TryGetValue(
                SeatID, out clsShowtimeSeat? Seat))
            {
                return Seat;
            }

            return null;
        }


        public clsShowtimeSeat? FindSeat(int Row, int Column)
        {
            clsSeat? Seat = _SeatManager.FindSeat(Row, Column);

            if (Seat == null)
                return null;

            return FindSeat(Seat.SeatID);
        }


        public bool ContainsSeat(int SeatID)
        {
            return _Seats.ContainsKey(SeatID);
        }


        public bool ContainsSeat(int Row, int Column)
        {
            return FindSeat(Row, Column) != null;
        }


        public bool ReserveSeat(int SeatID)
        {
            clsShowtimeSeat? Seat = FindSeat(SeatID);

            if (Seat == null)
                return false;

            if (!Seat.Reserve())
                return false;

            _ReservedSeatsCount++;

            return true;
        }


        public bool ReserveSeat(int Row, int Column)
        {
            clsShowtimeSeat? Seat = FindSeat(Row, Column);

            if (Seat == null)
                return false;

            return ReserveSeat(Seat.SeatID);
        }


        public bool CancelReservation(int SeatID)
        {
            clsShowtimeSeat? Seat = FindSeat(SeatID);

            if (Seat == null)
                return false;

            if (!Seat.CancelReservation())
                return false;

            _ReservedSeatsCount--;

            return true;
        }


        public bool CancelReservation(int Row, int Column)
        {
            clsShowtimeSeat? Seat = FindSeat(Row, Column);

            if (Seat == null)
                return false;

            return CancelReservation(Seat.SeatID);
        }


        public bool? IsSeatReserved(int SeatID)
        {
            clsShowtimeSeat? Seat = FindSeat(SeatID);

            if (Seat == null)
                return null;

            return Seat.IsReserved;
        }


        public bool? IsSeatReserved(int Row, int Column)
        {
            clsShowtimeSeat? Seat = FindSeat(Row, Column);

            if (Seat == null)
                return null;

            return Seat.IsReserved;
        }


        public IEnumerable<clsShowtimeSeat> GetAllSeats()
        {
            foreach (clsSeat Seat in _SeatManager.GetAllSeats())
            {
                yield return _Seats[Seat.SeatID];
            }
        }


        public IEnumerable<clsShowtimeSeat> GetAvailableSeats()
        {
            foreach (clsShowtimeSeat Seat in GetAllSeats())
            {
                if (!Seat.IsReserved)
                    yield return Seat;
            }
        }


        public IEnumerable<clsShowtimeSeat> GetReservedSeats()
        {
            foreach (clsShowtimeSeat Seat in GetAllSeats())
            {
                if (Seat.IsReserved)
                    yield return Seat;
            }
        }


        public int? FindFirstAvailableSeatID()
        {
            foreach (clsShowtimeSeat Seat in GetAvailableSeats())
            {
                return Seat.SeatID;
            }

            return null;
        }
    }
    public class clsMovie
{
    public int MovieID { get; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public TimeSpan Duration { get; private set; }

    public clsMovie(int id, string name,
                    string description, TimeSpan duration)
    {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Invalid movie name.");

            if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));

        MovieID = id;
        Name = name;
        Description = description;
        Duration = duration;
    }
}

    public class clsMovieManager
    {
        private readonly Dictionary<int, clsMovie> _Movies;
        private readonly clsPrefixSearch<clsMovie> _Search;


        public int MoviesCount => _Movies.Count;


        public clsMovieManager()
        {
            _Movies = new Dictionary<int, clsMovie>();

            _Search = new clsPrefixSearch<clsMovie>(
                _Movies.Values,
                Movie => Movie.Name);
        }


        public bool AddMovie(clsMovie Movie)
        {
            if (Movie == null)
                return false;

            if (!_Movies.TryAdd(Movie.MovieID, Movie))
                return false;

            _Search.Add(Movie);

            return true;
        }


        public bool RemoveMovie(int MovieID)
        {
            clsMovie? Movie = FindMovie(MovieID);

            if (Movie == null)
                return false;

            if (!_Search.Remove(Movie))
                return false;

            return _Movies.Remove(MovieID);
        }

        public bool ContainsMovie(int MovieID)
        {
            return _Movies.ContainsKey(MovieID);
        }


        public clsMovie? FindMovie(int MovieID)
        {
            return _Movies.TryGetValue(MovieID, out clsMovie? Movie)
                ? Movie
                : null;
        }



        public IEnumerable<clsMovie> GetAllMovies()
        {
            foreach (clsMovie Movie in _Movies.Values)
            {
                yield return Movie;
            }
        }


        public IEnumerable<clsMovie> SearchMovies(string Prefix)
        {
            return _Search.Search(Prefix);
        }
    }

    public class clsShowtime
    {
        public int ShowtimeID { get; }

        public clsMovie Movie { get; }

        public clsShowtimeHall Hall { get; }

        public DateTime StartTime { get; }

        public DateTime EndTime { get; }

        public decimal TicketPrice { get; }

        public int AvailableSeatsCount =>
            Hall.AvailableSeatsCount;


        public clsShowtime(int ID, clsMovie Movie,
                           clsHall Hall, DateTime StartTime,
                           decimal TicketPrice)
        {
            ShowtimeID = ID;

            this.Movie = Movie;

            this.Hall = new clsShowtimeHall(Hall);

            this.StartTime = StartTime;

            EndTime = StartTime.Add(Movie.Duration);

            this.TicketPrice = TicketPrice;
        }


        private clsShowtime(DateTime StartTime)
        {
            this.StartTime = StartTime;
        }


        public static clsShowtime CreateSearchKey(DateTime StartTime)
        {
            return new clsShowtime(StartTime);
        }


        public int? FindFirstAvailableSeatID()
        {
            return Hall.FindFirstAvailableSeatID();
        }
    }

    public class clsReservation
    {
        public int ReservationID { get; }

        public int? PersonID { get; }

        public int ShowtimeID { get; }

        public int SeatID { get; }

        public decimal TicketPrice { get; }

        public DateTime ReservationDate { get; }

        public clsReservation(int ID,
                              int ShowtimeID,
                              int SeatID,
                              decimal TicketPrice = 0,
                              int? PersonID = null)
        {
            ReservationID = ID;

            this.ShowtimeID = ShowtimeID;

            this.SeatID = SeatID;

            this.TicketPrice = TicketPrice;

            this.PersonID = PersonID;

            ReservationDate = DateTime.Now;
        }
    }

    public class clsReservationManager
    {
        private readonly Dictionary<int, clsReservation>
            _Reservations;

        public int ReservationsCount => _Reservations.Count;

        public clsReservationManager()
        {
            _Reservations = new Dictionary<int, clsReservation>();
        }

        public bool ReserveSeat(int ReservationID,
                                clsShowtime Showtime,
                                int? PersonID = null)
        {
            if (ReservationID <= 0 ||
                _Reservations.ContainsKey(ReservationID))
                return false;

            if (DateTime.Now >= Showtime.EndTime)
                return false;

            int? SeatID = Showtime.FindFirstAvailableSeatID();

            if (SeatID == null)
                return false;

            if (!Showtime.Hall.ReserveSeat(SeatID.Value))
                return false;

            clsReservation Reservation = new clsReservation(
                ReservationID,
                Showtime.ShowtimeID,
                SeatID.Value,
                Showtime.TicketPrice,
                PersonID
            );

            _Reservations.Add(ReservationID, Reservation);

            return true;
        }

        public clsReservation? FindReservation(int ReservationID)
        {
            return _Reservations.TryGetValue(
                ReservationID, out clsReservation? Reservation)
                ? Reservation
                : null;
        }

        public bool ContainsReservation(int ReservationID)
        {
            return _Reservations.ContainsKey(ReservationID);
        }

        public IEnumerable<clsReservation> GetAllReservations()
        {
            foreach (clsReservation Reservation in _Reservations.Values)
            {
                yield return Reservation;
            }
        }

        public IEnumerable<clsReservation> GetReservationsByShowtime(
            int ShowtimeID)
        {
            foreach (clsReservation Reservation in _Reservations.Values)
            {
                if (Reservation.ShowtimeID == ShowtimeID)
                    yield return Reservation;
            }
        }
    }

    public class clsHallSchedule
    {
        private readonly SortedSet<clsShowtime> _Showtimes;

        private readonly TimeSpan _BreakTime;

        public int HallID { get; }

        public int ShowtimesCount => _Showtimes.Count;


        public clsHallSchedule(int HallID, TimeSpan BreakTime)
        {
            if (HallID <= 0)
                throw new ArgumentOutOfRangeException(nameof(HallID));

            if (BreakTime < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(BreakTime));

            this.HallID = HallID;

            _BreakTime = BreakTime;

            _Showtimes = new SortedSet<clsShowtime>(
                Comparer<clsShowtime>.Create(
                    (S1, S2) => S1.StartTime.CompareTo(S2.StartTime)));
        }


        public bool IsAvailable(DateTime StartTime, DateTime EndTime)
        {
            if (EndTime <= StartTime)
                return false;

            clsShowtime SearchKey =
                clsShowtime.CreateSearchKey(StartTime);

            clsShowtime? PreviousShowtime = _Showtimes.GetViewBetween(
                clsShowtime.CreateSearchKey(DateTime.MinValue),
                SearchKey).Max;

            clsShowtime? NextShowtime = _Showtimes.GetViewBetween(
                SearchKey,
                clsShowtime.CreateSearchKey(DateTime.MaxValue)).Min;


            if (PreviousShowtime != null &&
                StartTime < PreviousShowtime.EndTime.Add(_BreakTime))
            {
                return false;
            }

            if (NextShowtime != null &&
                EndTime.Add(_BreakTime) > NextShowtime.StartTime)
            {
                return false;
            }

            return true;
        }


        public bool AddShowtime(clsShowtime Showtime)
        {
            if (Showtime == null)
                return false;

            if (Showtime.Hall.HallID != HallID)
                return false;

            if (!IsAvailable(Showtime.StartTime, Showtime.EndTime))
                return false;

            return _Showtimes.Add(Showtime);
        }


        public bool RemoveShowtime(int ShowtimeID)
        {
            clsShowtime? Showtime = FindShowtime(ShowtimeID);

            if (Showtime == null)
                return false;

            return _Showtimes.Remove(Showtime);
        }


        public clsShowtime? FindShowtime(int ShowtimeID)
        {
            foreach (clsShowtime Showtime in _Showtimes)
            {
                if (Showtime.ShowtimeID == ShowtimeID)
                    return Showtime;
            }

            return null;
        }


        public IEnumerable<clsShowtime> GetAllShowtimes()
        {
            foreach (clsShowtime Showtime in _Showtimes)
            {
                yield return Showtime;
            }
        }
    }

    public class clsShowtimeManager
    {
        private readonly Dictionary<int, clsShowtime>
            _Showtimes;

        private readonly Dictionary<int, clsHallSchedule>
            _HallSchedules;

        private readonly TimeSpan _BreakTime;


        public int ShowtimesCount => _Showtimes.Count;


        public clsShowtimeManager(TimeSpan BreakTime)
        {
            if (BreakTime < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(BreakTime));

            _BreakTime = BreakTime;

            _Showtimes =
                new Dictionary<int, clsShowtime>();

            _HallSchedules =
                new Dictionary<int, clsHallSchedule>();
        }


        public bool AddShowtime(int ShowtimeID,
                                clsMovie Movie,
                                clsHall Hall,
                                DateTime StartTime,
                                decimal TicketPrice)
        {
            if (Movie == null || Hall == null)
                return false;

            if (ShowtimeID <= 0 || TicketPrice < 0)
                return false;

            if (_Showtimes.ContainsKey(ShowtimeID))
                return false;

            if (Movie.Duration <= TimeSpan.Zero)
                return false;


            if (!_HallSchedules.TryGetValue(
                Hall.HallID, out clsHallSchedule? Schedule))
            {
                Schedule = new clsHallSchedule(
                    Hall.HallID, _BreakTime);
            }


            clsShowtime Showtime = new clsShowtime(
                ShowtimeID, Movie, Hall, StartTime, TicketPrice);


            if (!Schedule.AddShowtime(Showtime))
                return false;


            _HallSchedules.TryAdd(Hall.HallID, Schedule);

            _Showtimes.Add(ShowtimeID, Showtime);

            return true;
        }


        public clsShowtime? FindShowtime(int ShowtimeID)
        {
            return _Showtimes.TryGetValue(
                ShowtimeID, out clsShowtime? Showtime)
                ? Showtime : null;
        }


        public bool ContainsShowtime(int ShowtimeID)
        {
            return _Showtimes.ContainsKey(ShowtimeID);
        }


        public bool RemoveShowtime(int ShowtimeID)
        {
            clsShowtime? Showtime = FindShowtime(ShowtimeID);

            if (Showtime == null)
                return false;

            if (Showtime.Hall.ReservedSeatsCount > 0)
                return false;

            if (!_HallSchedules.TryGetValue(
                Showtime.Hall.HallID,
                out clsHallSchedule? Schedule))
            {
                return false;
            }

            if (!Schedule.RemoveShowtime(ShowtimeID))
                return false;

            _Showtimes.Remove(ShowtimeID);

            if (Schedule.ShowtimesCount == 0)
            {
                _HallSchedules.Remove(Showtime.Hall.HallID);
            }

            return true;
        }


        public IEnumerable<clsShowtime> GetAllShowtimes()
        {
            foreach (clsShowtime Showtime in _Showtimes.Values)
            {
                yield return Showtime;
            }
        }


        public IEnumerable<clsShowtime> GetShowtimesByHall(int HallID)
        {
            if (!_HallSchedules.TryGetValue(
                HallID, out clsHallSchedule? Schedule))
            {
                yield break;
            }

            foreach (clsShowtime Showtime in Schedule.GetAllShowtimes())
            {
                yield return Showtime;
            }
        }


        public IEnumerable<clsShowtime> GetShowtimesByMovie(int MovieID)
        {
            foreach (clsShowtime Showtime in _Showtimes.Values)
            {
                if (Showtime.Movie.MovieID == MovieID)
                    yield return Showtime;
            }
        }


        public IEnumerable<clsShowtime> GetShowtimesByDate(DateTime Date)
        {
            foreach (clsShowtime Showtime in _Showtimes.Values)
            {
                if (Showtime.StartTime.Date == Date.Date)
                    yield return Showtime;
            }
        }
    }



    public class clsCinemaManager
    {
        private readonly clsMovieManager _MovieManager;

        private readonly clsHallManager _HallManager;

        private readonly clsShowtimeManager _ShowtimeManager;

        private readonly clsReservationManager _ReservationManager;


        public int MoviesCount => _MovieManager.MoviesCount;

        public int HallsCount => _HallManager.HallsCount;

        public int ShowtimesCount => _ShowtimeManager.ShowtimesCount;

        public int ReservationsCount =>
            _ReservationManager.ReservationsCount;


        public clsCinemaManager()
        {
            _MovieManager = new clsMovieManager();

            _HallManager = new clsHallManager();

            _ShowtimeManager = new clsShowtimeManager(
                TimeSpan.FromHours(3));

            _ReservationManager = new clsReservationManager();
        }


        // Movies

        public bool AddMovie(clsMovie Movie)
        {
            return _MovieManager.AddMovie(Movie);
        }


        public clsMovie? FindMovie(int MovieID)
        {
            return _MovieManager.FindMovie(MovieID);
        }


        public IEnumerable<clsMovie> GetAllMovies()
        {
            return _MovieManager.GetAllMovies();
        }


        // Halls

        public bool AddHall(clsHall Hall)
        {
            return _HallManager.AddHall(Hall);
        }


        public clsHall? FindHall(int HallID)
        {
            return _HallManager.FindHall(HallID);
        }


        public IEnumerable<clsHall> GetAllHalls()
        {
            return _HallManager.GetAllHalls();
        }


        // Showtimes

        public bool AddShowtime(int ShowtimeID,
                                int MovieID,
                                int HallID,
                                DateTime StartTime,
                                decimal TicketPrice)
        {
            clsMovie? Movie = _MovieManager.FindMovie(MovieID);

            if (Movie == null)
                return false;


            clsHall? Hall = _HallManager.FindHall(HallID);

            if (Hall == null)
                return false;


            return _ShowtimeManager.AddShowtime(
                ShowtimeID,
                Movie,
                Hall,
                StartTime,
                TicketPrice);
        }


        public clsShowtime? FindShowtime(int ShowtimeID)
        {
            return _ShowtimeManager.FindShowtime(ShowtimeID);
        }


        public bool RemoveShowtime(int ShowtimeID)
        {
            return _ShowtimeManager.RemoveShowtime(ShowtimeID);
        }


        public IEnumerable<clsShowtime> GetAllShowtimes()
        {
            return _ShowtimeManager.GetAllShowtimes();
        }


        public IEnumerable<clsShowtime> GetShowtimesByHall(int HallID)
        {
            return _ShowtimeManager.GetShowtimesByHall(HallID);
        }


        public IEnumerable<clsShowtime> GetShowtimesByMovie(int MovieID)
        {
            return _ShowtimeManager.GetShowtimesByMovie(MovieID);
        }


        public IEnumerable<clsShowtime> GetShowtimesByDate(DateTime Date)
        {
            return _ShowtimeManager.GetShowtimesByDate(Date);
        }


        // Reservations

        public bool ReserveSeat(int ReservationID,
                                int ShowtimeID,
                                int? PersonID = null)
        {
            clsShowtime? Showtime =
                _ShowtimeManager.FindShowtime(ShowtimeID);

            if (Showtime == null)
                return false;


            return _ReservationManager.ReserveSeat(
                ReservationID,
                Showtime,
                PersonID);
        }


        public clsReservation? FindReservation(int ReservationID)
        {
            return _ReservationManager.FindReservation(ReservationID);
        }


        public IEnumerable<clsReservation> GetAllReservations()
        {
            return _ReservationManager.GetAllReservations();
        }


        public IEnumerable<clsReservation> GetReservationsByShowtime(
            int ShowtimeID)
        {
            return _ReservationManager.GetReservationsByShowtime(
                ShowtimeID);
        }

        public IEnumerable<clsMovie> SearchMovies(string Prefix)
        {
            return _MovieManager.SearchMovies(Prefix);
        }
    }

    public static class clsCinemaPrinter
    {
        private static void _PrintSeparator()
        {
            Console.WriteLine(
                "----------------------------------------");
        }


        // =====================================
        // Movies
        // =====================================

        public static void PrintMovie(clsMovie Movie)
        {
            Console.WriteLine($"Movie ID: {Movie.MovieID}");

            Console.WriteLine($"Name: {Movie.Name}");

            Console.WriteLine($"Duration: {Movie.Duration}");
        }


        public static void PrintAllMovies(
            IEnumerable<clsMovie> Movies)
        {
            foreach (clsMovie Movie in Movies)
            {
                PrintMovie(Movie);

                _PrintSeparator();
            }
        }


        // =====================================
        // Seats
        // =====================================

        public static void PrintSeat(clsSeat Seat)
        {
            Console.WriteLine($"Seat ID: {Seat.SeatID}");

            Console.WriteLine($"Row: {Seat.RowNumber + 1}");

            Console.WriteLine($"Column: {Seat.ColumnNumber + 1}");
        }


        public static void PrintAllSeats(
            IEnumerable<clsSeat> Seats)
        {
            foreach (clsSeat Seat in Seats)
            {
                PrintSeat(Seat);

                _PrintSeparator();
            }
        }


        // =====================================
        // Physical Halls
        // =====================================

        public static void PrintHall(clsHall Hall)
        {
            Console.WriteLine($"Hall ID: {Hall.HallID}");

            Console.WriteLine($"Name: {Hall.Name}");

            Console.WriteLine($"Rows: {Hall.RowsCount}");

            Console.WriteLine($"Total Seats: {Hall.TotalSeatsCount}");

            Console.WriteLine();

            Console.WriteLine("          SCREEN");

            Console.WriteLine();


            for (int Row = 0; Row < Hall.RowsCount; Row++)
            {
                int SeatsCount = Hall.GetRowSeatsCount(Row);

                Console.Write($"Row {Row + 1}: ");

                for (int Column = 0; Column < SeatsCount; Column++)
                {
                    clsSeat? Seat = Hall.FindSeat(Row, Column);

                    if (Seat != null)
                    {
                        Console.Write($"[{Seat.SeatID:D3}] ");
                    }
                }

                Console.WriteLine();
            }
        }


        public static void PrintAllHalls(
            IEnumerable<clsHall> Halls)
        {
            foreach (clsHall Hall in Halls)
            {
                PrintHall(Hall);

                _PrintSeparator();
            }
        }


        // =====================================
        // Showtime Halls
        // =====================================

        public static void PrintHall(clsShowtimeHall Hall)
        {
            Console.WriteLine($"Hall ID: {Hall.HallID}");

            Console.WriteLine($"Name: {Hall.Name}");

            Console.WriteLine($"Rows: {Hall.RowsCount}");

            Console.WriteLine($"Total: {Hall.TotalSeatsCount}");

            Console.WriteLine($"Available: {Hall.AvailableSeatsCount}");

            Console.WriteLine($"Reserved: {Hall.ReservedSeatsCount}");

            Console.WriteLine();

            Console.WriteLine("          SCREEN");

            Console.WriteLine();


            for (int Row = 0; Row < Hall.RowsCount; Row++)
            {
                int SeatsCount = Hall.GetRowSeatsCount(Row);

                Console.Write($"Row {Row + 1}: ");

                for (int Column = 0; Column < SeatsCount; Column++)
                {
                    bool? IsReserved =
                        Hall.IsSeatReserved(Row, Column);

                    if (IsReserved == true)
                    {
                        Console.Write("[X] ");
                    }
                    else if (IsReserved == false)
                    {
                        Console.Write("[O] ");
                    }
                    else
                    {
                        Console.Write("[?] ");
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            Console.WriteLine("O = Available");

            Console.WriteLine("X = Reserved");

            Console.WriteLine("? = Unknown");
        }


        public static void PrintAvailableSeats(
            clsShowtimeHall Hall)
        {
            Console.WriteLine("AVAILABLE SEATS");

            PrintAllSeats(Hall.GetAvailableSeats());
        }


        public static void PrintReservedSeats(
            clsShowtimeHall Hall)
        {
            Console.WriteLine("RESERVED SEATS");

            PrintAllSeats(Hall.GetReservedSeats());
        }


        // =====================================
        // Showtimes
        // =====================================

        public static void PrintShowtime(clsShowtime Showtime)
        {
            Console.WriteLine(
                $"Showtime ID: {Showtime.ShowtimeID}");

            Console.WriteLine(
                $"Movie: {Showtime.Movie.Name}");

            Console.WriteLine(
                $"Hall: {Showtime.Hall.Name}");

            Console.WriteLine(
                $"Start: {Showtime.StartTime}");

            Console.WriteLine(
                $"End: {Showtime.EndTime}");

            Console.WriteLine(
                $"Ticket Price: {Showtime.TicketPrice}");

            Console.WriteLine(
                $"Total Seats: {Showtime.Hall.TotalSeatsCount}");

            Console.WriteLine(
                $"Available Seats: {Showtime.Hall.AvailableSeatsCount}");

            Console.WriteLine(
                $"Reserved Seats: {Showtime.Hall.ReservedSeatsCount}");
        }


        public static void PrintShowtimeDetails(
            clsShowtime Showtime)
        {
            PrintShowtime(Showtime);

            _PrintSeparator();

            PrintHall(Showtime.Hall);
        }


        public static void PrintAllShowtimes(
            IEnumerable<clsShowtime> Showtimes)
        {
            foreach (clsShowtime Showtime in Showtimes)
            {
                PrintShowtime(Showtime);

                _PrintSeparator();
            }
        }


        public static void PrintAllShowtimesDetails(
            IEnumerable<clsShowtime> Showtimes)
        {
            foreach (clsShowtime Showtime in Showtimes)
            {
                PrintShowtimeDetails(Showtime);

                _PrintSeparator();
            }
        }


        // =====================================
        // Reservations
        // =====================================

        public static void PrintReservation(
            clsReservation Reservation)
        {
            Console.WriteLine(
                $"Reservation ID: {Reservation.ReservationID}");

            Console.WriteLine(
                $"Showtime ID: {Reservation.ShowtimeID}");

            Console.WriteLine(
                $"Seat ID: {Reservation.SeatID}");


            if (Reservation.PersonID.HasValue)
            {
                Console.WriteLine(
                    $"Person ID: {Reservation.PersonID.Value}");
            }
            else
            {
                Console.WriteLine("Person: Guest");
            }


            Console.WriteLine(
                $"Ticket Price: {Reservation.TicketPrice}");

            Console.WriteLine(
                $"Reservation Date: {Reservation.ReservationDate}");
        }


        public static void PrintAllReservations(
            IEnumerable<clsReservation> Reservations)
        {
            foreach (clsReservation Reservation in Reservations)
            {
                PrintReservation(Reservation);

                _PrintSeparator();
            }
        }


        // =====================================
        // Cinema Summary
        // =====================================

        public static void PrintCinemaSummary(
            int MoviesCount,
            int HallsCount,
            int ShowtimesCount,
            int ReservationsCount)
        {
            Console.WriteLine("\n\n\t\t\t\tCINEMA SUMMARY");

            _PrintSeparator();

            Console.WriteLine($"Movies: {MoviesCount}");

            Console.WriteLine($"Halls: {HallsCount}");

            Console.WriteLine($"Showtimes: {ShowtimesCount}");

            Console.WriteLine($"Reservations: {ReservationsCount}");

            _PrintSeparator();
        }

        public static void PrintSeat(clsShowtimeSeat Seat)
        {
            PrintSeat(Seat.Seat);

            Console.WriteLine(
                $"Is Reserved: {Seat.IsReserved}");
        }


        public static void PrintAllSeats(
            IEnumerable<clsShowtimeSeat> Seats)
        {
            foreach (clsShowtimeSeat Seat in Seats)
            {
                PrintSeat(Seat);

                _PrintSeparator();
            }
        }
    }


    // كل هذه الكلاسات والدوال في طبقة العرض

    public static class clsCinemaInput
    {
        public static int? LiveSearch(clsCinemaManager Cinema)
        {
            string Prefix = "";

            int SelectedIndex = 0;

            Console.WriteLine("\n===== LIVE MOVIE SEARCH =====");

            int StartRow = Console.CursorTop;

            int PreviousLines = 0;

            while (true)
            {
                // Clear previous search results

                Console.SetCursorPosition(0, StartRow);

                for (int i = 0; i < PreviousLines; i++)
                {
                    Console.WriteLine(
                        new string(' ', Console.BufferWidth - 1));
                }

                Console.SetCursorPosition(0, StartRow);


                // Search Movies

                List<clsMovie> Results =
                    Cinema.SearchMovies(Prefix).ToList();


                // Print Search Results

                Console.WriteLine($"Search: {Prefix}");

                Console.WriteLine("------------------------------");

                if (Results.Count == 0)
                {
                    Console.WriteLine("No movies found.");
                }
                else
                {
                    for (int i = 0; i < Results.Count; i++)
                    {
                        clsMovie Movie = Results[i];

                        if (i == SelectedIndex)
                        {
                            Console.ForegroundColor =
                                ConsoleColor.Green;

                            Console.WriteLine(
                                $"> {Movie.MovieID} - {Movie.Name}");

                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine(
                                $"  {Movie.MovieID} - {Movie.Name}");
                        }
                    }
                }

                Console.WriteLine("------------------------------");

                Console.WriteLine("Up/Down: Select Movie");
                Console.WriteLine("Enter: Confirm");
                Console.WriteLine("Escape: Cancel");

                PreviousLines = Console.CursorTop - StartRow;


                // Read User Input

                ConsoleKeyInfo Key = Console.ReadKey(true);


                // Cancel Search

                if (Key.Key == ConsoleKey.Escape)
                {
                    return null;
                }


                // Confirm Selected Movie

                if (Key.Key == ConsoleKey.Enter)
                {
                    if (Results.Count > 0)
                    {
                        return Results[SelectedIndex].MovieID;
                    }
                }


                // Move Selection Up

                else if (Key.Key == ConsoleKey.UpArrow)
                {
                    if (SelectedIndex > 0)
                    {
                        SelectedIndex--;
                    }
                }


                // Move Selection Down

                else if (Key.Key == ConsoleKey.DownArrow)
                {
                    if (SelectedIndex < Results.Count - 1)
                    {
                        SelectedIndex++;
                    }
                }


                // Remove Character

                else if (Key.Key == ConsoleKey.Backspace)
                {
                    if (Prefix.Length > 0)
                    {
                        Prefix = Prefix.Remove(Prefix.Length - 1);

                        SelectedIndex = 0;
                    }
                }


                // Add Character

                else if (!char.IsControl(Key.KeyChar))
                {
                    Prefix += Key.KeyChar;

                    SelectedIndex = 0;
                }
            }
        }

        public static int? SelectShowtime(
    clsCinemaManager Cinema, int MovieID)
        {
            List<clsShowtime> Showtimes =
                Cinema.GetShowtimesByMovie(MovieID)
                      .OrderBy(Showtime => Showtime.StartTime)
                      .ToList();

            if (Showtimes.Count == 0)
            {
                Console.WriteLine("No showtimes available.");
                return null;
            }

            int SelectedIndex = 0;

            Console.WriteLine("\n===== SELECT SHOWTIME =====");

            int StartRow = Console.CursorTop;

            while (true)
            {
                Console.SetCursorPosition(0, StartRow);

                for (int i = 0; i < Showtimes.Count; i++)
                {
                    clsShowtime Showtime = Showtimes[i];

                    if (i == SelectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("> ");
                    }
                    else
                    {
                        Console.Write("  ");
                    }

                    Console.WriteLine(
                        $"{Showtime.StartTime:dd/MM/yyyy hh:mm tt}" +
                        $" | {Showtime.Hall.Name}" +
                        $" | Price: {Showtime.TicketPrice}" +
                        $" | Available: {Showtime.AvailableSeatsCount}");

                    Console.ResetColor();
                }

                Console.WriteLine("------------------------------");
                Console.WriteLine("Up/Down: Select Showtime");
                Console.WriteLine("Enter: Confirm");
                Console.WriteLine("Escape: Cancel");

                ConsoleKeyInfo Key = Console.ReadKey(true);

                if (Key.Key == ConsoleKey.Enter)
                {
                    return Showtimes[SelectedIndex].ShowtimeID;
                }
                else if (Key.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                else if (Key.Key == ConsoleKey.UpArrow)
                {
                    if (SelectedIndex > 0)
                    {
                        SelectedIndex--;
                    }
                }
                else if (Key.Key == ConsoleKey.DownArrow)
                {
                    if (SelectedIndex < Showtimes.Count - 1)
                    {
                        SelectedIndex++;
                    }
                }
            }
        }
    }
    private static void SimulateReservations(
    clsCinemaManager Cinema,
    int ShowtimeID,
    int NumberOfPeople,
    ref int ReservationID,
    ref int PersonID)
    {
        Console.WriteLine(
            $"\nSimulating reservations for Showtime {ShowtimeID}");

        for (int i = 0; i < NumberOfPeople; i++)
        {
            bool Reserved = Cinema.ReserveSeat(
                ReservationID,
                ShowtimeID,
                PersonID);

            if (Reserved)
            {
                Console.WriteLine(
                    $"Person {PersonID}: Reservation successful.");

                ReservationID++;
                PersonID++;
            }
            else
            {
                Console.WriteLine(
                    $"Person {PersonID}: Reservation failed.");

                PersonID++;
            }
        }
    }

    private static void TestAddShowtime(
    clsCinemaManager Cinema,
    int ShowtimeID,
    int MovieID,
    int HallID,
    DateTime StartTime,
    decimal TicketPrice)
    {
        clsMovie? Movie = Cinema.FindMovie(MovieID);

        clsHall? Hall = Cinema.FindHall(HallID);

        if (Movie == null || Hall == null)
        {
            Console.WriteLine("Movie or Hall not found.");

            return;
        }

        Console.WriteLine("\n====================================");

        Console.WriteLine($"Adding Movie: {Movie.Name}");

        Console.WriteLine($"Hall: {Hall.Name}");

        Console.WriteLine($"Start: {StartTime}");

        Console.WriteLine(
            $"End: {StartTime.Add(Movie.Duration)}");

        bool Added = Cinema.AddShowtime(
            ShowtimeID,
            MovieID,
            HallID,
            StartTime,
            TicketPrice);

        if (Added)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(
                "Showtime added successfully.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                "Cannot add this showtime.");

            Console.WriteLine(
                "The showtime may conflict with another showtime " +
                "or violate scheduling rules.");
        }

        Console.ResetColor();

        Console.WriteLine("====================================");
    }


    static void Main(string[] args)
    {
        clsCinemaManager Cinema = new clsCinemaManager();

        // ==========================================
        // 1. Create Halls
        // ==========================================

        clsHall Hall1 = new clsHall(
            1, "Hall 1",
            new int[] { 4, 5, 6, 6, 5 });

        clsHall Hall2 = new clsHall(
            2, "Hall 2",
            new int[] { 3, 4, 5, 6 });

        clsHall Hall3 = new clsHall(
            3, "Hall 3",
            new int[] { 5, 6, 7, 7, 6 });

        Cinema.AddHall(Hall1);
        Cinema.AddHall(Hall2);
        Cinema.AddHall(Hall3);


        // ==========================================
        // 2. Create Movies
        // ==========================================

        Cinema.AddMovie(new clsMovie(
            1, "Batman", "Action",
            TimeSpan.FromMinutes(120)));

        Cinema.AddMovie(new clsMovie(
            2, "Batman Returns", "Action",
            TimeSpan.FromMinutes(130)));

        Cinema.AddMovie(new clsMovie(
            3, "Batman Begins", "Action",
            TimeSpan.FromMinutes(140)));

        Cinema.AddMovie(new clsMovie(
            4, "Interstellar", "Science Fiction",
            TimeSpan.FromHours(3)));

        Cinema.AddMovie(new clsMovie(
            5, "Inception", "Science Fiction",
            TimeSpan.FromMinutes(150)));

        Cinema.AddMovie(new clsMovie(
            6, "The Dark Knight", "Action",
            TimeSpan.FromMinutes(150)));

        Cinema.AddMovie(new clsMovie(
            7, "Avatar", "Science Fiction",
            TimeSpan.FromMinutes(160)));

        Cinema.AddMovie(new clsMovie(
            8, "Titanic", "Drama",
            TimeSpan.FromMinutes(195)));

        Cinema.AddMovie(new clsMovie(
            9, "Gladiator", "Action",
            TimeSpan.FromMinutes(155)));

        Cinema.AddMovie(new clsMovie(
            10, "The Matrix", "Science Fiction",
            TimeSpan.FromMinutes(136)));


        // ==========================================
        // 3. Create Showtimes
        // ==========================================

        DateTime Date = DateTime.Today.AddDays(1);

        // Hall 1

        Cinema.AddShowtime(
            101, 2, 1,
            Date.AddHours(9), 35m);

        Cinema.AddShowtime(
            102, 1, 1,
            Date.AddHours(15), 30m);

        Cinema.AddShowtime(
            103, 3, 1,
            Date.AddHours(21), 40m);


        // Hall 2

        Cinema.AddShowtime(
            104, 4, 2,
            Date.AddHours(9), 50m);

        Cinema.AddShowtime(
            105, 5, 2,
            Date.AddHours(15), 45m);

        Cinema.AddShowtime(
            106, 6, 2,
            Date.AddHours(21), 40m);


        // Hall 3

        Cinema.AddShowtime(
            107, 7, 3,
            Date.AddHours(9), 50m);

        Cinema.AddShowtime(
            108, 8, 3,
            Date.AddHours(15), 45m);

        Cinema.AddShowtime(
            109, 9, 3,
            Date.AddHours(22), 40m);

        Cinema.AddShowtime(
            110, 10, 3,
            Date.AddDays(1).AddHours(9), 35m);


        // Same Hall, Same Movie, Different Showtime

        Cinema.AddShowtime(
            111, 2, 1,
            Date.AddDays(1).AddHours(9), 35m);


        // ==========================================
        // 4. Test Showtime Conflicts
        // ==========================================

        Console.WriteLine("\nTESTING SHOWTIME CONFLICTS");

        // Test 1: Same start time in the same hall

        TestAddShowtime(
            Cinema,
            112, 5, 1,
            Date.AddHours(9), 45m);


        // Test 2: Overlapping with an existing movie

        TestAddShowtime(
            Cinema,
            113, 7, 1,
            Date.AddHours(10), 50m);


        // Test 3: Violating the required break time

        TestAddShowtime(
            Cinema,
            114, 9, 1,
            Date.AddHours(12), 40m);


        // Test 4: Valid showtime

        TestAddShowtime(
            Cinema,
            115, 10, 1,
            Date.AddDays(1).AddHours(15), 45m);


        // ==========================================
        // 5. Print Movies and Showtimes
        // ==========================================

        Console.WriteLine("\nBEFORE RESERVATIONS");

        clsCinemaPrinter.PrintAllMovies(
            Cinema.GetAllMovies());

        clsCinemaPrinter.PrintAllShowtimes(
            Cinema.GetAllShowtimes());


        // ==========================================
        // 6. Ahmed Simulation
        // ==========================================

        Console.WriteLine(
            "\nAhmed is searching for a movie...");

        IEnumerable<clsMovie> AhmedSearch =
            Cinema.SearchMovies("Bat");

        clsCinemaPrinter.PrintAllMovies(AhmedSearch);

        clsCinemaPrinter.PrintAllShowtimes(
            Cinema.GetShowtimesByMovie(2));

        bool AhmedReserved =
            Cinema.ReserveSeat(1, 101, 1001);

        Console.WriteLine(
            $"Ahmed Reservation: {AhmedReserved}");


        // ==========================================
        // 7. Mohammed Simulation
        // ==========================================

        Console.WriteLine(
            "\nMohammed is searching for a movie...");

        IEnumerable<clsMovie> MohammedSearch =
            Cinema.SearchMovies("Inter");

        clsCinemaPrinter.PrintAllMovies(MohammedSearch);

        clsCinemaPrinter.PrintAllShowtimes(
            Cinema.GetShowtimesByMovie(4));

        bool MohammedReserved =
            Cinema.ReserveSeat(2, 104, 1002);

        Console.WriteLine(
            $"Mohammed Reservation: {MohammedReserved}");


        // ==========================================
        // 8. Simulate Many Customers
        // ==========================================

        int ReservationID = 3;

        int PersonID = 1003;


        // Hall 1 Showtimes

        SimulateReservations(
            Cinema, 101, 22,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 102, 19,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 103, 26,
            ref ReservationID, ref PersonID);


        // Hall 2 Showtimes

        SimulateReservations(
            Cinema, 104, 15,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 105, 18,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 106, 12,
            ref ReservationID, ref PersonID);


        // Hall 3 Showtimes

        SimulateReservations(
            Cinema, 107, 28,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 108, 30,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 109, 25,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 110, 15,
            ref ReservationID, ref PersonID);


        // Other Showtimes

        SimulateReservations(
            Cinema, 111, 5,
            ref ReservationID, ref PersonID);

        SimulateReservations(
            Cinema, 115, 20,
            ref ReservationID, ref PersonID);


        // ==========================================
        // 9. Test Reservation in a Full Hall
        // ==========================================

        Console.WriteLine("\nTESTING FULL SHOWTIME");

        bool FullHallReservation = Cinema.ReserveSeat(
            ReservationID,
            103,
            PersonID);

        if (FullHallReservation)
        {
            Console.WriteLine("Reservation successful.");

            ReservationID++;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                "Reservation failed: Showtime is fully booked.");

            Console.ResetColor();
        }

        PersonID++;


        // ==========================================
        // 10. Print Cinema After Reservations
        // ==========================================

        Console.WriteLine("\nAFTER RESERVATIONS");

        clsCinemaPrinter.PrintAllShowtimesDetails(
            Cinema.GetAllShowtimes());


        // ==========================================
        // 11. Ali Interactive Simulation
        // ==========================================

        Console.WriteLine("\nWelcome to the Cinema!");

        int? MovieID = clsCinemaInput.LiveSearch(Cinema);

        if (MovieID != null)
        {
            int? ShowtimeID =
                clsCinemaInput.SelectShowtime(
                    Cinema, MovieID.Value);

            if (ShowtimeID != null)
            {
                clsShowtime? SelectedShowtime =
                    Cinema.FindShowtime(ShowtimeID.Value);

                if (SelectedShowtime != null)
                {
                    clsCinemaPrinter.PrintShowtimeDetails(
                        SelectedShowtime);

                    if (SelectedShowtime.AvailableSeatsCount == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;

                        Console.WriteLine(
                            "\nSorry, this showtime is fully booked.");

                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(
                            "\nConfirm reservation (Y/N): ");

                        string Answer =
                            Console.ReadLine() ?? "";

                        if (Answer.Trim().ToUpperInvariant() == "Y")
                        {
                            bool Reserved = Cinema.ReserveSeat(
                                ReservationID,
                                ShowtimeID.Value,
                                PersonID);

                            if (Reserved)
                            {
                                Console.ForegroundColor =
                                    ConsoleColor.Green;

                                Console.WriteLine(
                                    "\nReservation successful!");

                                Console.ResetColor();

                                clsReservation? Reservation =
                                    Cinema.FindReservation(
                                        ReservationID);

                                if (Reservation != null)
                                {
                                    clsCinemaPrinter.PrintReservation(
                                        Reservation);
                                }

                                ReservationID++;
                                PersonID++;
                            }
                            else
                            {
                                Console.WriteLine(
                                    "Reservation failed.");
                            }
                        }
                        else
                        {
                            Console.WriteLine(
                                "Reservation cancelled.");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("No showtime selected.");
            }
        }
        else
        {
            Console.WriteLine("No movie selected.");
        }


        // ==========================================
        // 12. Print All Reservations
        // ==========================================

        Console.WriteLine("\nALL RESERVATIONS");

        clsCinemaPrinter.PrintAllReservations(
            Cinema.GetAllReservations());


        // ==========================================
        // 13. Test Independent Seat States
        // ==========================================

        clsShowtime? Showtime1 =
            Cinema.FindShowtime(101);

        clsShowtime? Showtime2 =
            Cinema.FindShowtime(111);

        Console.WriteLine("\nFIRST SHOWTIME");

        if (Showtime1 != null)
        {
            clsCinemaPrinter.PrintShowtimeDetails(Showtime1);
        }

        Console.WriteLine("\nSECOND SHOWTIME");

        if (Showtime2 != null)
        {
            clsCinemaPrinter.PrintShowtimeDetails(Showtime2);
        }


        // ==========================================
        // 14. Print Cinema Summary
        // ==========================================

        clsCinemaPrinter.PrintCinemaSummary(
            Cinema.MoviesCount,
            Cinema.HallsCount,
            Cinema.ShowtimesCount,
            Cinema.ReservationsCount);
    }
}