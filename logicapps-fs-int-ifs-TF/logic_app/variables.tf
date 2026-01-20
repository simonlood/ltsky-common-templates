variable "location" {
  description = "Azure location"
  type        = string
}

variable "resource_group_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "resource_group_id" {
  description = "ID of the Resource Group"
  type        = string
}

variable "diagnostic_settings_id" {
  description = "ID of the Resource Group"
  type        = string
}

variable "logic_apps" {
  description = "List of logic apps to create"
  type = list(object({
    logic_app_name            = string,
    diagnostic_settings_name  = string,
  }))
}

variable "tags" {
    description = "Tags used for logic apps"
    type = object({})
}