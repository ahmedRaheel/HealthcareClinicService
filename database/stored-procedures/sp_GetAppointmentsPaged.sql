CREATE PROCEDURE sp_GetAppointmentsPaged AS BEGIN SELECT Id, PatientId, DoctorId, AppointmentDate, Status FROM Appointments; END
