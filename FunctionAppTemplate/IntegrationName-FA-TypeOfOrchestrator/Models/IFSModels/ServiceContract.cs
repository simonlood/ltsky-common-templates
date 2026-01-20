namespace IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;

public class ServiceContract
{
    public string contractId { get; set; } = string.Empty;
    public int lineNo { get; set; }
    public string contractName { get; set; } = string.Empty;
    public string customerNo { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public ContractIdRef contractIdRef { get; set; } = new();
}


public class ContractIdRef
{
    public string ContractId { get; set; } = string.Empty;
    public string CPCode { get; set; } = string.Empty;
    public string Cf_Org_Code { get; set; } = string.Empty;
}
