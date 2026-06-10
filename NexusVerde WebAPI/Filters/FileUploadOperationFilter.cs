using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Any;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NexusVerde.WebAPI.Filters;

/// <summary>
/// OperationFilter para suportar upload de arquivo IFormFile no Swagger.
/// Permite que o Swagger UI exiba o campo de upload de arquivo para endpoints multipart/form-data.
/// </summary>
public class FileUploadOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Verificar se o endpoint consome multipart/form-data
        var isFormDataRequest = context.MethodInfo.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.ConsumesAttribute), false)
            .Cast<Microsoft.AspNetCore.Mvc.ConsumesAttribute>()
            .Any(x => x.ContentTypes.Any(ct => ct.Contains("multipart/form-data")));

        if (!isFormDataRequest)
            return;

        // Verificar se há parâmetro IFormFile
        var formFileParams = context.MethodInfo.GetParameters()
            .Where(p => p.ParameterType == typeof(Microsoft.AspNetCore.Http.IFormFile) ||
                       (p.ParameterType.IsGenericType && 
                        p.ParameterType.GetGenericArguments().Any(t => t == typeof(Microsoft.AspNetCore.Http.IFormFile))))
            .ToList();

        if (!formFileParams.Any())
            return;

        // Configurar requestBody para multipart/form-data
        operation.RequestBody = new OpenApiRequestBody
        {
            Content = new Dictionary<string, OpenApiMediaType>
            {
                {
                    "multipart/form-data",
                    new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                {
                                    "imagem",
                                    new OpenApiSchema
                                    {
                                        Type = "string",
                                        Format = "binary",
                                        Description = "Arquivo de imagem para análise"
                                    }
                                },
                                {
                                    "linhas",
                                    new OpenApiSchema
                                    {
                                        Type = "integer",
                                        Default = new OpenApiInteger(10),
                                        Description = "Número de linhas da grade"
                                    }
                                },
                                {
                                    "colunas",
                                    new OpenApiSchema
                                    {
                                        Type = "integer",
                                        Default = new OpenApiInteger(10),
                                        Description = "Número de colunas da grade"
                                    }
                                }
                            },
                            Required = new HashSet<string> { "imagem" }
                        }
                    }
                }
            }
        };
    }
}


