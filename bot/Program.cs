using HiveBot;
using MyBot.Commands;
using MyBot.Tools;

HiveBotBuilder builder = HiveBotBuilder.Create(args);

builder.AddTools<PartyTools>();
builder.AddCommands<AskCommand>();
builder.AddCommands<RollCommand>();

await builder.Build().RunAsync();
