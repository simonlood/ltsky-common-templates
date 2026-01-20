# terraform global varaibles

// Point to existing resource group where resources should be provisioned
resource_group_name = "fs-int-cons-swe-ifs-rg-test"

location = "Sweden Central"

// Only lower case allowed and no special charactersaz
// Will be used for function app
storage_account_name       = "fsintconsifsfasttest"
storage_account_access_key = "7v2rnGw52w0u/iPUfIeP0/keAbS8Hu47TjmzvXGLo0y4aYvy0gDl8yf8lKuWjXS7eHPo21Ld5PEp+AStS4IshQ=="

function_app_name = "fs-int-ifs-fa-articletoifs-test"

// Add or remove tags as needed
function_app_tags = {
  Environment     = "test",
  IaC             = true,
  ServiceProvider = "azureRM L&T",
  Owner           = "simon.lood@l-t.se"
}

function_app_plan_name = "fs-int-ifs-asp-articletoifs-test"