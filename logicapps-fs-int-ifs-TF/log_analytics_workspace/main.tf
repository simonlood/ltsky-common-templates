data "azurerm_log_analytics_workspace" "loganalytics" {
  name                = var.log_analytics_name
  resource_group_name = var.resource_group_name
}