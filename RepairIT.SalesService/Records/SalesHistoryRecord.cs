namespace RepairIT.SalesService;

public record SalesHistoryRecord(
    int SaleId,
    decimal Amount,
    DateTime SaleDate,
    string ComputerName,
    string ComputerBrand,
    string CustomerFirstName,
    string CustomerLastName
);