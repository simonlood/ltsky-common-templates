# terraform global varaibles

// Point to existing resource group where resources should be provisioned
resource_group_name = "fs-int-cons-swe-common-rg-test"

location = "Sweden Central"

// Only lower case allowed and no special charactersaz
// Will be used for function app
storage_account_name       = "fsintconscommonfasttest"
storage_account_access_key = "jWhfRYeAbPxMsyk7M22WoOBB5xbsQYdFwM/+cWUtZA9ZsKYCF1GkOcudSJXQp1Dc0OsjPKzYgL/3+AStGC51iA=="

function_app_name = "fs-int-jernhusen-fa-import-workorderorchestrator-test"

// Add or remove tags as needed
function_app_tags = {
  Environment     = "test",
  IaC             = true,
  ServiceProvider = "azureRM L&T",
  Owner           = "simon.lood@l-t.se"
}

function_app_plan_name = "fs-int-jernhusen-asp-import-workorderorchestrator-test"