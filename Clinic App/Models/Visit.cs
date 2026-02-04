using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic_App.Models
{
    public class Visit
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public DateTime VisitDate { get; set; } = DateTime.Now;

        public string MainComplaint { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string DrugAllergy { get; set; } = string.Empty;
        public string Examination { get; set; } = string.Empty;
        public string TreatmentPlan { get; set; } = string.Empty;
        public string Procedure { get; set; } = string.Empty;
        public string Medication { get; set; } = string.Empty;
        public decimal Payment { get; set; }
    }
}
