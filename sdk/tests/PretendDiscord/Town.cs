using System.Collections.Concurrent;
using System.Text;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace PretendDiscord;

public sealed class Town
{
    private const int MessageContentFlag = 1 << 19;

    private readonly ConcurrentQueue<Post> posts = [];
    private readonly ConcurrentDictionary<string, Hook> hooks = [];
    private readonly ConcurrentDictionary<string, Room> calls = [];

    public Member Bot { get; } = new Member("1000000000000000001", "Raven", true);

    public string Token => string.Join('.', Convert.ToBase64String(Encoding.ASCII.GetBytes(Bot.Id)).TrimEnd('='), "GmadeU", "pretend-token-of-a-pretend-bot-0001");

    public bool ReadsMessages { get; set; } = true;

    public List<Server> Servers { get; } = [];

    public Wire Wire { get; } = new Wire();

    public IReadOnlyList<CommandPayload> Commands { get; set; } = [];

    public int CommandsSent { get; set; }

    public int Typed { get; set; }

    public bool AllowsHooks { get; set; } = true;

    public string? RefusesPosts { get; set; }

    public IReadOnlyList<Post> Posts => [.. posts];

    public IReadOnlyCollection<Hook> Hooks => [.. hooks.Values];

    public ConcurrentQueue<CallAnswerPayload> CallAnswers { get; } = [];

    public ConcurrentQueue<string> Names { get; } = [];

    public ApplicationPayload Application => new ApplicationPayload(Bot.Id, ReadsMessages ? MessageContentFlag : 0, Bot.Name, string.Empty, "none", Owner: Bot.User);

    public Server FindServerOf(string room)
    {
        return Servers.First((Server server) => server.Rooms.Any((Room known) => known.Id == room));
    }

    public Room FindRoom(string id)
    {
        return Servers.SelectMany((Server server) => server.Rooms).FirstOrDefault((Room room) => room.Id == id) ?? new Room(id, string.Empty, Room.Private);
    }

    public Hook AddHook(string room, string name, bool hasPicture)
    {
        Hook hook = new Hook(Ids.Next(), room, name, hasPicture);
        hooks[hook.Id] = hook;
        return hook;
    }

    public void RemoveHook(string id)
    {
        hooks.TryRemove(id, out _);
    }

    public Hook? FindHook(string id)
    {
        return hooks.GetValueOrDefault(id);
    }

    public Post Add(Post post)
    {
        posts.Enqueue(post);
        return post;
    }

    public Post? Find(string id)
    {
        return posts.FirstOrDefault((Post post) => post.Id == id);
    }

    public Room RoomOfCall(string token)
    {
        return calls[token];
    }

    public async Task<Post> SayAsync(Member who, Room room, string text, string? answerTo = null, params string[] files)
    {
        Post post = Add(new Post(Ids.Next(), room.Id, who.Id, text));
        post.AnswerTo = answerTo;
        await Wire.SendAsync("MESSAGE_CREATE", Describe(post, who, room, files));
        return post;
    }

    public Task PressAsync(Member who, Room room, Post post, string label)
    {
        Button button = post.Buttons.First((Button shown) => shown.Label == label);
        CallPayload call = Call(3, who, room, new CallDataPayload(button.Name, 2));
        return Wire.SendAsync("INTERACTION_CREATE", call with { Message = Describe(post, Bot, room) });
    }

    public Task FillInAsync(Member who, Room room, string form, string field, string words)
    {
        RowPayload row = new RowPayload(1, [new ButtonPayload(4, field, Id: 2, Value: words)], 1);
        return Wire.SendAsync("INTERACTION_CREATE", Call(5, who, room, new CallDataPayload(form, Components: [row])));
    }

    public Task CommandAsync(Member who, Room room, string name, params OptionPayload[] options)
    {
        return Wire.SendAsync("INTERACTION_CREATE", Call(2, who, room, new CallDataPayload(Id: Ids.Next(), Name: name, Type: 1, Options: options)));
    }

    public MessagePayload Describe(Post post, Member author, Room room, params string[] files)
    {
        Server? server = room.Type == Room.Private ? null : FindServerOf(room.Id);
        Hook? hook = hooks.GetValueOrDefault(post.Author);
        Post? before = post.AnswerTo is null ? null : Find(post.AnswerTo);
        return new MessagePayload(
            post.Id,
            room.Id,
            before is null ? 0 : 19,
            post.Content,
            DateTimeOffset.UtcNow.ToString("O"),
            hook is null ? author.User : new UserPayload(hook.Id, hook.Name, null, "0000", true),
            [.. (server?.Members ?? []).Append(Bot).Where((Member member) => post.Content.Contains($"<@{member.Id}>", StringComparison.Ordinal)).Select((Member member) => member.User)],
            [.. files.Select(FileOf)],
            post.Components,
            GuildId: server?.Id,
            Member: server is null ? null : author.Describe(),
            WebhookId: hook?.Id,
            MessageReference: before is null ? null : new ReferencePayload(before.Id, room.Id),
            ReferencedMessage: before is null ? null : Describe(new Post(before.Id, before.Room, before.Author, before.Content), WriterOf(before, server), room));
    }

    private static FilePayload FileOf(string name)
    {
        string address = $"https://cdn.test/{name}";
        return new FilePayload(Ids.Next(), name, 100, address, address, name.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "application/pdf");
    }

    private Member WriterOf(Post post, Server? server)
    {
        return server?.Members.FirstOrDefault((Member member) => member.Id == post.Author) ?? Bot;
    }

    private CallPayload Call(int type, Member who, Room room, CallDataPayload data)
    {
        string token = $"call-token-{Ids.Next()}";
        calls[token] = room;
        if (room.Type == Room.Private)
        {
            return new CallPayload(Ids.Next(), Bot.Id, type, token, room.Id, new RoomPayload(room.Id, room.Type), data, User: who.User);
        }

        Server server = FindServerOf(room.Id);
        return new CallPayload(Ids.Next(), Bot.Id, type, token, room.Id, room.Describe(server.Id, Bot.Id, 0), data, server.Id, who.Describe());
    }
}
