using System.Collections.Generic;
using UnityEngine;
using OpenAI_API;
using TMPro;
using UnityEngine.UI;
using OpenAI_API.Chat;
using System;
using OpenAI_API.Models;
public class OpenAIController : MonoBehaviour
{
    public TMP_Text textField;
    public TMP_InputField inputField;
    public Button okButton;
    private OpenAIAPI api;
    private List<ChatMessage> messages;


    private void Start()
    {
        api = new OpenAIAPI(Environment.GetEnvironmentVariable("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", EnvironmentVariableTarget.User));
        StartConversation();
        okButton.onClick.AddListener(() => GetResponse());
    }

    private void StartConversation()
    {
        messages = new List<ChatMessage> { new ChatMessage(ChatMessageRole.System,"Hello There!") };
        inputField.text = "";
        string startString = "Hiya!!";
        textField.text = startString;
        Debug.Log(startString);
    }

    private async void GetResponse()
    {
        if(inputField.text.Length < 1) {
            return; 
        }
        //Disables the ok button
        okButton.enabled = false;

        // Fill the user message from the input field 
        ChatMessage userMessage = new ChatMessage();
        userMessage.Role = ChatMessageRole.User;
        userMessage.Content = inputField.text; 
        if(userMessage.Content.Length > 100)
        {
            userMessage.Content = userMessage.Content.Substring(0,100);
        }
        Debug.Log(string.Format("{0}: {1}",userMessage.rawRole,userMessage.Content));

        messages.Add(userMessage);
        textField.text = string.Format("You: {0}", userMessage.Content);
        inputField.text = "";
        
        var chatResult = await api.Chat.CreateChatCompletionAsync(new ChatRequest()
            {
                Model = Model.ChatGPTTurbo,
                Temperature = 0.1,
                MaxTokens = 50,
                Messages = messages

            });
        // Get the response message
        ChatMessage responseMessage = new ChatMessage();
        responseMessage.Role = chatResult.Choices[0].Message.Role;
        responseMessage.Content = chatResult.Choices[0].Message.Content;
        Debug.Log(string.Format("{0}: {1}", responseMessage.rawRole, responseMessage.Content));

        messages.Add(responseMessage);
        textField.text = string.Format("You: {0}\n \nGuard: {1}", userMessage.Content, responseMessage.Content);
        okButton.enabled = true;

    }
}
