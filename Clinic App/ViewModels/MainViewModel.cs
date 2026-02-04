using Clinic_App.Data;
using Clinic_App.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Clinic_App.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly ClinicDbContext _db = new();

        public ObservableCollection<Patient> Patients { get; } = new();

        // Full set of patients loaded from the database (unfiltered)
        private readonly List<Patient> _allPatients = new();

        [ObservableProperty]
        private Patient? selectedPatient;

        [ObservableProperty]
        private Visit? selectedVisit;

        [ObservableProperty]
        private string searchQuery = string.Empty;

        public MainViewModel()
        {
            _db.Database.Migrate();
            LoadPatients();
        }

        private void LoadPatients()
        {
            _allPatients.Clear();
            Patients.Clear();

            foreach (var p in _db.Patients.Include(p => p.Visits))
            {
                // Ensure Visits is an ObservableCollection so WPF receives change notifications
                if (p.Visits is not ObservableCollection<Visit>)
                {
                    p.Visits = new ObservableCollection<Visit>(p.Visits);
                }

                _allPatients.Add(p);
            }

            ApplyFilter();
        }

        // Called by the source generator when SearchQuery changes
        partial void OnSearchQueryChanged(string value)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            Patients.Clear();

            var q = (SearchQuery ?? string.Empty).Trim();

            IEnumerable<Patient> filtered;
            if (string.IsNullOrWhiteSpace(q))
            {
                filtered = _allPatients;
            }
            else
            {
                filtered = _allPatients.Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Phone) && p.Phone.Contains(q, StringComparison.OrdinalIgnoreCase)));
            }

            foreach (var p in filtered)
            {
                Patients.Add(p);
            }
        }

        [RelayCommand]
        private void AddPatient()
        {
            var patient = new Patient { Name = "New Patient" };
            _db.Patients.Add(patient);
            _db.SaveChanges();

            // Keep both complete and filtered collections up to date
            _allPatients.Add(patient);
            // Only add to Patients if it matches current filter
            var q = (SearchQuery ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(q) ||
                (!string.IsNullOrEmpty(patient.Name) && patient.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(patient.Phone) && patient.Phone.Contains(q, StringComparison.OrdinalIgnoreCase)))
            {
                Patients.Add(patient);
            }

            SelectedPatient = patient;
        }

        [RelayCommand]
        private void AddVisit()
        {
            if (SelectedPatient == null) return;

            var visit = new Visit { Patient = SelectedPatient };

            _db.Visits.Add(visit);
            _db.SaveChanges();

            if (!SelectedPatient.Visits.Contains(visit))
            {
                SelectedPatient.Visits.Add(visit);
            }

            SelectedVisit = visit;
        }

        [RelayCommand]
        private void SaveVisit()
        {
            if (SelectedVisit == null) return;

            _db.SaveChanges();

            OnPropertyChanged(nameof(SelectedPatient));
        }
    }
}
