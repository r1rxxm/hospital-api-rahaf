using HospitalApi.Models;
using HospitalApi.Services;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Data
{
    public class SeedingData
    {
        public static async Task SeedAsync(HospitalDbContext context)
        {
            //seeding departments first:
            var departmentNames = new[]
       {
            "Cardiology",
            "Neurology",
            "Pediatrics",
            "Radiology"
        };

            foreach (var name in departmentNames)
            {
                if (!await context.Departments.AnyAsync(d => d.Name == name))
                {
                    context.Departments.Add(new Department
                    {
                        Name = name,
                        Location = $"Building {name[0]}"
                    });
                }
            }

            await context.SaveChangesAsync();

            //seeding doctors next:
            var doctorData = new[]
        {
            ("Dr. Amina Hassan", "Cardiology", "Cardiology"),
            ("Dr. Omar Khalid", "Cardiology", "Cardiology"),
            ("Dr. Sara Mahmoud", "Neurology", "Neurology"),
            ("Dr. Adam Youssef", "Neurology", "Neurology"),
            ("Dr. Lina Ahmed", "Pediatrics", "Pediatrics"),
            ("Dr. Faisal Ali", "Pediatrics", "Pediatrics"),
            ("Dr. Noor Ibrahim", "Radiology", "Radiology"),
            ("Dr. Zain Malik", "Radiology", "Radiology"),
            ("Dr. Huda Saleh", "Cardiology", "Cardiology"),
            ("Dr. Kareem Nasser", "Neurology", "Neurology"),
            ("Dr. Mariam Adel", "Pediatrics", "Pediatrics")
        };

            foreach (var item in doctorData)
            {
                var (name, specialty, departmentName) = item;

                var exists = await context.Doctors
                    .AnyAsync(d => d.FullName == name);

                if (exists)
                    continue;

                var department = await context.Departments
                    .FirstAsync(d => d.Name == departmentName);

                context.Doctors.Add(new Doctor
                {
                    FullName = name,
                    Speciality = specialty,
                    DepartmentId = department.Id
                });
            }

            await context.SaveChangesAsync();

            //patients, appointments and prescriptions

            var patientData = new[]
        {
            ("DEMO-0001", "John Smith", new DateOnly(1990, 4, 12), "0551000001"),
            ("DEMO-0002", "Maya Johnson", new DateOnly(1985, 8, 21), "0551000002"),
            ("DEMO-0003", "Ahmed Hassan", new DateOnly(2000, 2, 5), "0551000003"),
            ("DEMO-0004", "Layla Omar", new DateOnly(1995, 11, 14), "0551000004"),
            ("DEMO-0005", "Daniel Brown", new DateOnly(1978, 6, 30), "0551000005"),
            ("DEMO-0006", "Noura Ali", new DateOnly(2002, 1, 9), "0551000006"),
            ("DEMO-0007", "Michael Davis", new DateOnly(1992, 3, 17), "0551000007"),
            ("DEMO-0008", "Salma Ibrahim", new DateOnly(1988, 9, 25), "0551000008"),
            ("DEMO-0009", "Yusuf Malik", new DateOnly(1975, 12, 3), "0551000009"),
            ("DEMO-0010", "Emma Wilson", new DateOnly(1998, 7, 19), "0551000010"),
            ("DEMO-0011", "Hassan Kareem", new DateOnly(2005, 5, 11), "0551000011")
        };

            foreach (var item in patientData)
            {
                var (mrn, name, dob, phone) = item;

                if (await context.Patients.AnyAsync(p => p.MRN == mrn))
                    continue;

                context.Patients.Add(new Patient
                {
                    MRN = mrn,
                    FullName = name,
                    DateOfBirth = dob,
                    Phone = phone
                });
            }

            await context.SaveChangesAsync();

            // 4. Seed appointments only once.
            // DEMO-0001 is used as the marker for the initial demo batch.
            var demoBatchExists = await context.Appointments
                .AnyAsync(a => a.Patient.MRN == "DEMO-0001");

            if (demoBatchExists)
                return;

            var doctors = await context.Doctors
                .Where(d => doctorData.Select(x => x.Item1).Contains(d.FullName))
                .OrderBy(d => d.Id)
                .ToListAsync();

            var patients = await context.Patients
                .Where(p => p.MRN.StartsWith("DEMO-"))
                .OrderBy(p => p.MRN)
                .ToListAsync();

            // Find the next Sunday-Thursday.
            var futureDate = ClinicTime.Today.AddDays(1);

            while (!ClinicTime.IsWorkingDay(futureDate))
            {
                futureDate = futureDate.AddDays(1);
            }

            var clinicOffset = ClinicTime.Offset;

            // 11 upcoming appointments, one per doctor.
            for (var i = 0; i < 11; i++)
            {
                var startTime = new DateTimeOffset(
                    futureDate.ToDateTime(
                        new TimeOnly(8, 0).AddMinutes(i * 30)),
                    clinicOffset);

                context.Appointments.Add(new Appointment
                {
                    DoctorId = doctors[i].Id,
                    PatientId = patients[i].Id,
                    StartTime = startTime,
                    AppointmentStatus = AppointmentStatus.Booked
                });
            }

            // 6 historical appointments for report testing.
            var historyDate = ClinicTime.Today.AddDays(-1);

            var historicalStatuses = new[]
            {
            AppointmentStatus.Completed,
            AppointmentStatus.Completed,
            AppointmentStatus.Completed,
            AppointmentStatus.Cancelled,
            AppointmentStatus.NoShow,
            AppointmentStatus.Completed
        };

            for (var i = 0; i < 6; i++)
            {
                var startTime = new DateTimeOffset(
                    historyDate.ToDateTime(
                        new TimeOnly(9, 0).AddMinutes(i * 30)),
                    clinicOffset);

                context.Appointments.Add(new Appointment
                {
                    DoctorId = doctors[i].Id,
                    PatientId = patients[i].Id,
                    StartTime = startTime,
                    AppointmentStatus = historicalStatuses[i]
                });
            }

            await context.SaveChangesAsync();

        }
    }
}