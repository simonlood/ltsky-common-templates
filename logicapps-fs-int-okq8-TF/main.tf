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
data "azurerm_resource_group" "integration_ifs" {
  name = var.resource_group_name_ifs
}

// Resource Group
data "azurerm_resource_group" "integration_common" {
  name = var.resource_group_name_common
}

module "log_analytics" {
  source              = "./log_analytics_workspace"
  log_analytics_name  = var.log_analytics_name
  resource_group_name = data.azurerm_resource_group.integration_ifs.name
}

module "logic_app" {
  source                 = "./logic_app"
  location               = var.location
  resource_group_name    = data.azurerm_resource_group.integration_common.name
  resource_group_id      = data.azurerm_resource_group.integration_common.id
  diagnostic_settings_id = module.log_analytics.log_analytics_workspace_id
  logic_apps             = var.logic_apps
  tags                   = var.logic_app_tags
}
