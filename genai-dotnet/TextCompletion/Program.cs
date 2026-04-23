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

#region Basic Completion
// send promt and get response from model
//var prompt = "What is AI ? Explain max in 20 words";
//Console.WriteLine($"Prompt: {prompt}");

//// Create a chat completion request
//ChatResponse response = await client.GetResponseAsync(prompt);
//Console.WriteLine($"Response:\n{response}");
//Console.WriteLine($"token used: in={response.Usage?.InputTokenCount}, out:{response.Usage?.OutputTokenCount}");
#endregion

#region Streaming Completion
// send promt and get response from model
//var prompt = "What is AI ? Explain max in 200 words";
//Console.WriteLine($"Prompt: {prompt}");

// Create a chat completion request
//var responseStream = client.GetStreamingResponseAsync(prompt);
//await foreach (var response in responseStream)
//{
//    Console.Write($"Response:\n{response.Text}");
//}

#endregion

#region Clasification

//var ClasificationPrompt = """
//    Please classify the following sentences into categories:
//    - 'Complaint'
//    - 'Suggestion'
//    - 'Praise'
//    - 'Other'.

//    1) "I Love the new layout!"
//    2) "You should add a night mode"
//    3) "When I try to log in, it keeps failing"
//    4) "This app is decent"
//    """;

//Console.WriteLine($"Prompt: {ClasificationPrompt}");

//ChatResponse response = await client.GetResponseAsync(ClasificationPrompt);

//Console.WriteLine($"Response:\n{response}");

#endregion Summarization

#region Summarization
//var SummarizationPrompt = """
//    Please summarize the following text in one sentence:
//    "Artificial Intelligence (AI) is a branch of computer science that focuses on creating intelligent machines capable of performing tasks that typically require human intelligence. AI encompasses various subfields, including machine learning, natural language processing, computer vision, and robotics. The goal of AI is to develop systems that can learn from data, adapt to new information, and make decisions or predictions based on patterns and insights. AI has applications in various industries, such as healthcare, finance, transportation, and entertainment, and it continues to evolve rapidly, shaping the future of technology and society."
//    """;
//Console.WriteLine($"Prompt: {SummarizationPrompt}");

//ChatResponse response = await client.GetResponseAsync(SummarizationPrompt);

//Console.WriteLine($"Response:\n{response}");
#endregion

#region Sentiment Analysis
//var SentimentAnalysisPrompt = """
//    You wil analyze the sentiment of the following folowing products reviews and classify them as 'Positive', 'Negative', or 'Neutral':
//    1) "This product exceeded my expectations! Highly recommend it."
//    2) "The product is okay, but it has some flaws."
//    3) "I am very disappointed with this product. It broke after one use."
//    """;
//Console.WriteLine($"Prompt: {SentimentAnalysisPrompt}");

//ChatResponse response = await client.GetResponseAsync(SentimentAnalysisPrompt);

//Console.WriteLine($"Response:\n{response}");
#endregion

#region Structured output

var StructuredOutputPrompt = """
    You will extract the following information from the given text and provide it in a structured format (JSON):
    - Name
    - Age
    - Occupation
    - Location
    Text: "John Doe is a 30-year-old software engineer living in New York City."
    """;

Console.WriteLine($"Prompt: {StructuredOutputPrompt}");

ChatResponse response = await client.GetResponseAsync(StructuredOutputPrompt);

Console.WriteLine($"Response:\n{response}");

#endregion