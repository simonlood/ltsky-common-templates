terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "=3.0.0"
    }
  }
}

provider "azurerm" {
  features {}
  skip_provider_registration = true
  subscription_id            = "63aaaedc-678c-4fcf-b8c6-a9e7e38a6d42"
}

// Resource Group
data "azurerm_resource_group" "integration_swe" {
  name = var.resource_group_name
}

module "function_app" {
  source                 = "./function_app"
  function_app_name      = var.function_app_name
  function_app_plan_name = var.function_app_plan_name
  storage_account_name   = var.storage_account_name
  resource_group_name    = data.azurerm_resource_group.integration_swe.name
  location               = var.location
  tags                   = var.function_app_tags
}
