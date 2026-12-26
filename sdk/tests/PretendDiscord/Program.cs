using PretendDiscord;

string address = args.FirstOrDefault() ?? "http://127.0.0.1:8226";
Town town = MadeUpTown.Build();
await using PretendServer server = await PretendServer.StartAsync(town, address);
Console.WriteLine($"The pretend Discord is on at {server.Api}");
Console.WriteLine($"Token of the bot: {town.Token}");
await server.WaitAsync();
