using System.Collections.Concurrent;
using System.Text;
using System.Text.Json.Nodes;
using PretendDiscord.World;

namespace PretendDiscord;

public sealed class Town
{
    public const int MessageContentFlag = 1 << 19;

    private readonly ConcurrentQueue<Post> posts = [];
    private readonly ConcurrentDictionary<string, Hook> hooks = [];
    private readonly ConcurrentDictionary<string, Room> calls = [];

    public Member Bot { get; } = new Member("1000000000000000001", "Raven", true);

    public string Token => string.Join('.', Convert.ToBase64String(Encoding.ASCII.GetBytes(Bot.Id)).TrimEnd('='), "GmadeU", "pretend-token-of-a-pretend-bot-0001");

    public bool ReadsMessages { get; set; } = true;

    public List<Server> Servers { get; } = [];

    public Wire Wire { get; } = new Wire();

    public JsonArray Commands { get; set; } = [];

    public int CommandsSent { get; set; }

    public int Typed { get; set; }

    public bool AllowsHooks { get; set; } = true;

    public string? RefusesPosts { get; set; }

    public IReadOnlyList<Post> Posts => [.. posts];

    public IReadOnlyCollection<Hook> Hooks => [.. hooks.Values];

    public ConcurrentQueue<JsonObject> Calls { get; } = [];

    public int Flags => ReadsMessages ? MessageContentFlag : 0;

    public Server FindServerOf(string room)
    {
        return Servers.First((Server server) => server.Rooms.Any((Room one) => one.Id == room));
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

    public Room? RoomOfCall(string token)
    {
        return calls.GetValueOrDefault(token);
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
        string name = post.Buttons.First(((string Label, string Name) button) => button.Label == label).Name;
        JsonObject data = new JsonObject { ["custom_id"] = name, ["component_type"] = 2 };
        JsonObject call = Call(3, who, room, data);
        call["message"] = Describe(post, Bot, room, []);
        return Wire.SendAsync("INTERACTION_CREATE", call);
    }

    public Task FillInAsync(Member who, Room room, string form, string field, string words)
    {
        JsonObject input = new JsonObject { ["type"] = 4, ["id"] = 2, ["custom_id"] = field, ["value"] = words };
        JsonObject row = new JsonObject { ["type"] = 1, ["id"] = 1, ["components"] = new JsonArray(input) };
        return Wire.SendAsync("INTERACTION_CREATE", Call(5, who, room, new JsonObject { ["custom_id"] = form, ["components"] = new JsonArray(row) }));
    }

    public Task CommandAsync(Member who, Room room, string name, params (string Name, int Type, JsonNode Value)[] options)
    {
        JsonArray given = [];
        foreach ((string option, int type, JsonNode value) in options)
        {
            given.Add((JsonNode)new JsonObject { ["name"] = option, ["type"] = type, ["value"] = value });
        }

        return Wire.SendAsync("INTERACTION_CREATE", Call(2, who, room, new JsonObject { ["id"] = Ids.Next(), ["name"] = name, ["type"] = 1, ["options"] = given }));
    }

    public JsonObject Describe(Post post, Member author, Room room, string[] files)
    {
        Server? server = room.Type == Room.Private ? null : FindServerOf(room.Id);
        JsonObject message = new JsonObject
        {
            ["id"] = post.Id,
            ["channel_id"] = room.Id,
            ["type"] = post.AnswerTo is null ? 0 : 19,
            ["content"] = post.Content,
            ["timestamp"] = DateTimeOffset.UtcNow.ToString("O"),
            ["edited_timestamp"] = null,
            ["tts"] = false,
            ["pinned"] = false,
            ["mention_everyone"] = false,
            ["author"] = AuthorOf(post, author),
            ["mentions"] = Mentioned(post.Content, server),
            ["mention_roles"] = new JsonArray(),
            ["attachments"] = new JsonArray([.. files.Select((string file) => (JsonNode)new JsonObject { ["id"] = Ids.Next(), ["filename"] = file, ["size"] = 100, ["url"] = $"https://cdn.test/{file}", ["proxy_url"] = $"https://cdn.test/{file}", ["content_type"] = file.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "application/pdf" })]),
            ["embeds"] = new JsonArray(),
            ["components"] = post.Components.DeepClone(),
            ["flags"] = 0,
        };
        if (server is not null)
        {
            message["guild_id"] = server.Id;
            message["member"] = author.Describe(false);
        }

        if (hooks.TryGetValue(post.Author, out Hook? hook))
        {
            message["webhook_id"] = hook.Id;
        }

        if (post.AnswerTo is not null && Find(post.AnswerTo) is Post before)
        {
            message["message_reference"] = new JsonObject { ["message_id"] = before.Id, ["channel_id"] = room.Id };
            Member writer = server?.Members.FirstOrDefault((Member one) => one.Id == before.Author) ?? Bot;
            message["referenced_message"] = Describe(new Post(before.Id, before.Room, before.Author, before.Content), writer, room, []);
        }

        return message;
    }

    private JsonObject AuthorOf(Post post, Member author)
    {
        return hooks.TryGetValue(post.Author, out Hook? hook)
            ? new JsonObject { ["id"] = hook.Id, ["username"] = hook.Name, ["discriminator"] = "0000", ["avatar"] = null, ["bot"] = true }
            : author.User;
    }

    private JsonArray Mentioned(string text, Server? server)
    {
        IEnumerable<Member> known = (server?.Members ?? []).Append(Bot);
        return [.. known.Where((Member one) => text.Contains($"<@{one.Id}>", StringComparison.Ordinal)).Select((Member one) => (JsonNode)one.User)];
    }

    private JsonObject Call(int type, Member who, Room room, JsonObject data)
    {
        string token = $"call-token-{Ids.Next()}";
        calls[token] = room;
        JsonObject call = new JsonObject
        {
            ["id"] = Ids.Next(),
            ["application_id"] = Bot.Id,
            ["type"] = type,
            ["token"] = token,
            ["version"] = 1,
            ["channel_id"] = room.Id,
            ["locale"] = "en-US",
            ["entitlements"] = new JsonArray(),
            ["authorizing_integration_owners"] = new JsonObject(),
            ["app_permissions"] = "0",
            ["data"] = data,
        };
        if (room.Type == Room.Private)
        {
            call["user"] = who.User;
            call["channel"] = new JsonObject { ["id"] = room.Id, ["type"] = room.Type };
            return call;
        }

        Server server = FindServerOf(room.Id);
        call["guild_id"] = server.Id;
        call["guild_locale"] = "en-US";
        call["channel"] = room.Describe(server.Id, Bot.Id, 0);
        JsonObject member = who.Describe(true);
        member["permissions"] = who.ManagesTheServer ? "2248473465835073" : "1071698660929";
        call["member"] = member;
        return call;
    }
}
