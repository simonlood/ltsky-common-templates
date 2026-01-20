# terraform global varaibles

// Point to existing resource group where resources should be provisioned
resource_group_name = "fs-int-cons-swe-ifs-rg-test"

location = "Sweden Central"

log_analytics_name = "fs-int-cons-swe-ifs-log-test"

// Logic apps to be created with diagnostic setting name. Each logic app represents one object.
logic_apps = [{
  logic_app_name           = "fs-int-ifs-la-errortocustomer-test"
  diagnostic_settings_name = "fs-int-ifs-ds-errortocustomer"
  },
  {
    logic_app_name           = "fs-int-ifs-la-getcustomerinfo-test"
    diagnostic_settings_name = "fs-int-ifs-ds-getcustomerinfo"
  },
  {
    logic_app_name           = "fs-int-ifs-la-getroundworkorder-test"
    diagnostic_settings_name = "fs-int-ifs-ds-getroundworkorder"
  },
  {
    logic_app_name           = "fs-int-ifs-la-pingfunctions-test"
    diagnostic_settings_name = "fs-int-ifs-ds-pingfunctions"
}]

// Add or remove tags as needed
logic_app_tags = {
  Environment     = "test",
  IaC             = true,
  ServiceProvider = "azureRM L&T",
  Owner           = "simon.lood@l-t.se"
}