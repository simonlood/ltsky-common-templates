output "logic_app_ids" {
  description = "The IDs of the created Logic Apps"
  value = { for app_key, app in azurerm_logic_app_workflow.logic_app : app_key => app.id }
}

output "logic_app_names" {
  description = "The names of the created Logic Apps"
  value = { for app_key, app in azurerm_logic_app_workflow.logic_app : app_key => app.name }
}

