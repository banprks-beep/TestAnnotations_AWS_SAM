using Amazon.Lambda.Core;
using Amazon.Lambda.Annotations;
using Amazon.Lambda.Annotations.APIGateway;
using Amazon.DynamoDBv2.DataModel;
using TestAnnotations.Models;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace TestAnnotations;

/// <summary>
/// A collection of sample Lambda functions that provide a REST api for doing simple math calculations. 
/// </summary>
public class Functions
{
    private readonly IDynamoDBContext _context;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <remarks>
    /// The <see cref="ICalculatorService"/> implementation that we
    /// instantiated in <see cref="Startup"/> will be injected here.
    /// 
    /// As an alternative, a dependency could be injected into each 
    /// Lambda function handler via the [FromServices] attribute.
    /// </remarks>
    public Functions(IDynamoDBContext context)
    {
        _context = context;
    }

    [LambdaFunction(MemorySize = 1024)]
    [HttpApi(LambdaHttpMethod.Post, template: "/developers")]
    public async Task<int> CreateDeveloper([FromBody] Developer request)
    {
        await _context.SaveAsync(request);
        return request.Id;
    }
    [LambdaFunction]
    [HttpApi(LambdaHttpMethod.Get, template: "/developers/{id}")]
    public async Task<Developer> GetDeveloper(int id)
    {
        var developer = await _context.LoadAsync<Developer>(id);
        return developer;
    }
    //NOtes:
    //to delete::sam delete --stack-name Annotation(name)
    //to build::sam build -t serverless.template
    //to deploy::sam deploy --guided (first time, if want to update the only:: sam deploy)
    //dynamoDB:: serverless.template(developers table ---- billing mode)



}