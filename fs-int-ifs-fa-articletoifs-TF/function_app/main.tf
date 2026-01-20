resource "azurerm_service_plan" "function_app_plan" {
  name                = var.function_app_plan_name
  resource_group_name = var.resource_group_name
  location            = var.location
  os_type             = "Windows"
  sku_name            = "Y1"
}

data "azurerm_storage_account" "function_storage" {
  name                = var.storage_account_name
  resource_group_name = var.resource_group_name
}

resource "azurerm_windows_function_app" "function_app" {
  name                       = var.function_app_name
  resource_group_name        = var.resource_group_name
  location                   = var.location
  
  service_plan_id            = azurerm_service_plan.function_app_plan.id
  storage_account_name       = data.azurerm_storage_account.function_storage.name
  storage_account_access_key = data.azurerm_storage_account.function_storage.primary_access_key

  https_only = true
  tags = var.tags

 site_config {
    application_stack {
      dotnet_version = "6"
      use_dotnet_isolated_runtime = true
    }

    ftps_state = "Disabled"
    use_32_bit_worker = true
    minimum_tls_version = "1.2"
    load_balancing_mode = "LeastRequests"
  }
}
