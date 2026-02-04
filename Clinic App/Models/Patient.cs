using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace Clinic_App.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Phone { get; set; } = string.Empty;

        public ObservableCollection<Visit> Visits { get; set; } = new ObservableCollection<Visit>();
    }
}
