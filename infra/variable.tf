locals {
    data = lookup(var.data, terraform.workspace)
}

variable "data" {}
variable "project_name" {}
