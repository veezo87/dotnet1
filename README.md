# dotnet

This is the first .NET project for veezo87

# Sub Projects

sandbox

astra-parser

# Specifications for the sub projects

## sandbox

This is a project completely for veezo to take care of, as a playground.

Help him start with a simple console project on .net 8. that prints Welcome to my sandbox., ask for the name and print the time, good morning or good evening or good afternoon, with the name.

Also, help him create a Person class. that has properties, firstname, lastname, dob, phonenumber. and instantiate it with an array (list of person) into a people variable. then populate the default objects in a for loop of 100. and after the for loop, assign some values to the first person object., by asking for the inputs from the console app.

## astra-parser

This will be for her C, she is going to create a .net 8 program, that will also have an asp.net startup.cs that will addmvc and a healthz endpoint for hosting on kubernetes. the kubectl is setup on her machine, not here., so once i Push the code she will be able to pull and push the k8s. the program.cs will task.run another function of a Parser.cs and in this parser there will two static methods. the first static method is StartParse which has a while loop and a try catch block. in the try block, only call the second parse static method. the catch will simply console log the error and continue to call the parse again in loop without crashing the program.

In the Parse method, read from an azure queue that is specified in the appsettings.json and then read the message one by one, the message could be in base 64? i am not sure, then print the first 20 bytes read from the message to the console.
