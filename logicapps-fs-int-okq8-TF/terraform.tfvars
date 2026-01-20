# terraform global varaibles

// Point to existing resource group where resources should be provisioned
resource_group_name_ifs    = "fs-int-cons-swe-ifs-rg-test"
resource_group_name_common = "fs-int-cons-swe-common-rg-test"

location = "Sweden Central"

log_analytics_name = "fs-int-cons-swe-ifs-log-test"

// Logic apps to be created with diagnostic setting name. Each logic app represents one object.
logic_apps = [{
  logic_app_name           = "fs-int-okq8-la-export-file-test"
  diagnostic_settings_name = "fs-int-okq8-ds-export-file"
  },
  {
    logic_app_name           = "fs-int-okq8-la-export-workorderstatus-test"
    diagnostic_settings_name = "fs-int-okq8-ds-export-workorderstatus"
  },
  {
    logic_app_name           = "fs-int-okq8-la-import-file-test"
    diagnostic_settings_name = "fs-int-okq8-ds-import-file"
  },
  {
    logic_app_name           = "fs-int-okq8-la-import-workorder-01-test"
    diagnostic_settings_name = "fs-int-okq8-ds-import-workorder-01"
  },
  {
    logic_app_name           = "fs-int-okq8-la-import-workorder-02-test"
    diagnostic_settings_name = "fs-int-okq8-ds-import-workorder-02"
}]

// Add or remove tags as needed
logic_app_tags = {
  Environment     = "test",
  IaC             = true,
  ServiceProvider = "azureRM L&T",
  Owner           = "simon.lood@l-t.se"
}