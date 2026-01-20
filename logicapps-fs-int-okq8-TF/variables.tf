variable "resource_group_name_ifs" {
  description = "Name of the Resource Group"
  type        = string
}

variable "resource_group_name_common" {
  description = "Name of the Resource Group"
  type        = string
}

variable "log_analytics_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "logic_apps" {
  description = "List of Logic Apps with their diagnostic settings"
  type = list(object({
    logic_app_name           = string
    diagnostic_settings_name = string
  }))
}

variable "logic_app_tags" {
  description = "Tags used for logic apps"
  type        = object({})
}

variable "location" {
  description = "Azure location"
  type        = string
}

