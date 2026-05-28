using System;
using System.Collections.ObjectModel;

namespace AccredX.ViewModels;

    public class PageviewsAreaChartViewModel
    {
        public ObservableCollection<DateCountValue> PageviewStats { get; set; }
        public PageviewsAreaChartViewModel()
        {
            PageviewStats = new ObservableCollection<DateCountValue>();
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                PageviewStats.Add(new DateCountValue(DateTime.Now.AddMonths(-i), rnd.Next(1, 30)));
            }

            //PageviewStats.Add(new DateCountValue("Jan", rnd.Next(200, 600)));
            //PageviewStats.Add(new DateCountValue("Feb", rnd.Next(200, 600)));
            //PageviewStats.Add(new DateCountValue("Mar", rnd.Next(200, 600)));
            //PageviewStats.Add(new DateCountValue("May", rnd.Next(200, 600)));
        }
    }
    public class DateCountValue
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
        public DateCountValue(DateTime date, int count)
        {
            Date = date;
            Count = count;
        }
        //public string Month { get; set; }
        //public int Count { get; set; }
        //public DateCountValue(string month, int count) {
        //    Month = month;
        //    Count = count;
        //}
    }
