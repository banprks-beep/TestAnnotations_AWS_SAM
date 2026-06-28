using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestAnnotations.Models
{
    [DynamoDBTable("developers")]
    public class Developer
    {
        [DynamoDBHashKey("id")]
        public int Id { get; set; }
        [DynamoDBProperty("name")]
        public string Name { get; set; } = string.Empty;
        [DynamoDBProperty("email")]
        public string Email { get; set; } = string.Empty;
    }
}
