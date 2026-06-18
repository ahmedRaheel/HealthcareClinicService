CREATE PROCEDURE sp_GetInvoicesPaged AS BEGIN SELECT Id, PatientId, Amount FROM Invoices; END
