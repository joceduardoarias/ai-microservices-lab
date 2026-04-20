// get credentials from user secrest 
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

 var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var apiKey = new ApiKeyCredential(config["GitHubModels:Token"]) ?? throw new InvalidOperationException("API key not found in user secrets.");
var options = new OpenAIClientOptions()
{
   Endpoint = new Uri("https://models.github.ai/inference")
};

// Create an instance of the OpenAI client
IChatClient client = new OpenAIClient(apiKey, options).GetChatClient("openai/gpt-5-mini").AsIChatClient();

// send promt and get response from model
var prompt = "What is AI ? Explain max in 20 words";
Console.WriteLine($"Prompt: {prompt}");

// Create a chat completion request
ChatResponse response = await client.GetResponseAsync(prompt);
Console.WriteLine($"Response:{response}");
Console.WriteLine($"token used: in={response.Usage?.InputTokenCount}, out:{response.Usage?.OutputTokenCount}");