variable "resource_group_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "function_app_tags" {
  description = "Tags used for logic apps"
  type        = object({})
}

variable "function_app_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "function_app_plan_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "storage_account_name" {
  description = "Name of the Resource Group"
  type        = string
}

variable "storage_account_access_key" {
  type        = string
  description = "Access key for storage account"
  sensitive   = true
}

variable "location" {
  description = "Azure location"
  type        = string
}

