CREATE PROCEDURE sp_GetPrescriptionsPaged AS BEGIN SELECT Id, AppointmentId, Notes FROM Prescriptions; END
