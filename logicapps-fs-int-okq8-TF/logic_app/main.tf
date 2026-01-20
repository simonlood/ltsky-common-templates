resource "azurerm_logic_app_workflow" "logic_app" {
  for_each            = { for app in var.logic_apps : app.logic_app_name => app }
  name                = each.value.logic_app_name
  location            = var.location
  resource_group_name = var.resource_group_name
  workflow_schema     = "https://schema.management.azure.com/providers/Microsoft.Logic/schemas/2016-06-01/workflowdefinition.json#"
  identity {
    type = "SystemAssigned"
  }
  tags = var.tags
}

locals {
  logic_apps_map = {
    for idx, app in var.logic_apps : app.logic_app_name => {
      diagnostic_settings_name = app.diagnostic_settings_name
    }
  }
}

// Add diagnostic setting 
resource "azurerm_monitor_diagnostic_setting" "int-dev-la" {  
for_each = azurerm_logic_app_workflow.logic_app

  name                        = local.logic_apps_map[each.key].diagnostic_settings_name
  target_resource_id          = each.value.id
  log_analytics_workspace_id  = var.diagnostic_settings_id

  log {
    category = "WorkflowRuntime"
    retention_policy {
      enabled = false
    }
  }

  lifecycle {
    ignore_changes = [log_analytics_workspace_id]
  }
}