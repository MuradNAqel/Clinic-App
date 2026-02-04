using Clinic_App.Data;
using Clinic_App.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Clinic_App.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly ClinicDbContext _db = new();

        public ObservableCollection<Patient> Patients { get; } = new();

        [ObservableProperty]
        private Patient? selectedPatient;

        public MainViewModel()
        {
            _db.Database.Migrate();
            LoadPatients();
        }

        private void LoadPatients()
        {
            Patients.Clear();
            foreach (var p in _db.Patients.Include(p => p.Visits))
                Patients.Add(p);
        }

        [RelayCommand]
        private void AddPatient()
        {
            var patient = new Patient { Name = "New Patient" };
            _db.Patients.Add(patient);
            _db.SaveChanges();

            Patients.Add(patient);
            SelectedPatient = patient;
        }

        [RelayCommand]
        private void AddVisit()
        {
            if (SelectedPatient == null) return;

            var visit = new Visit { PatientId = SelectedPatient.Id };
            _db.Visits.Add(visit);
            _db.SaveChanges();

            SelectedPatient.Visits.Add(visit);
            OnPropertyChanged(nameof(SelectedPatient));
        }
    }
}
