output "log_analytics_workspace_name" {
  value = data.azurerm_log_analytics_workspace.loganalytics.name
}

output "log_analytics_workspace_id" {
  value = data.azurerm_log_analytics_workspace.loganalytics.id
}
