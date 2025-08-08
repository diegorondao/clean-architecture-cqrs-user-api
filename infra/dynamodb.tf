resource "aws_dynamodb_table" "clean-architecture-cqrs-user-api" {
  name           = "clean-architecture-cqrs-user-api"
  billing_mode   = "PAY_PER_REQUEST"
  hash_key       = "pk"
  range_key      = "sk"

  attribute {
    name = "pk"
    type = "S"
  }

  attribute {
    name = "sk"
    type = "S"
  }

  global_secondary_index {
    name            = "gs-sk-pk"
    hash_key        = "sk"
    range_key       = "pk"
    projection_type = "ALL"
  }

  tags = {
    Environment = "development"
    Project     = "clean-architecture-cqrs-user-api"
  }
}
