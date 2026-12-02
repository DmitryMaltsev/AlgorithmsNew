using Android_Silver.ViewModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Entities.ExcelEntities
{
    public class BaseEntity : BindableBase
    {
        public ExcelEntity<string> Model { get; set; }
        public List<ExcelEntity<float>> ExcelEntities { get; set; } 
    }


    public class ExcelEntity<T> : BindableBase
    {
        private int _id;
        public int ID
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        private string _title;
        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        private T _value;

        public T Value
        {
            get { return _value; }
            set
            {
                _value = value;
            }
        }

    }
}
