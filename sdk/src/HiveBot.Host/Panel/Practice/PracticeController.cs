using HiveBot.Host.Practice;
using HiveBot.Ids;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Practice;

[ApiController]
[Route("api/practice")]
public sealed class PracticeController(PracticeRoom room, PracticeSession session, PracticeAnswers answers) : ControllerBase
{
    [HttpGet]
    public PracticeView Show()
    {
        return room.Show();
    }

    [HttpPut]
    public PracticeView Begin(PracticeBody body)
    {
        if (string.IsNullOrWhiteSpace(body.Agent))
        {
            throw new PanelRefusedException("Choose an agent first.");
        }

        session.Begin(new AgentId(body.Agent), body.Way);
        return room.Show();
    }

    [HttpDelete]
    public async Task<PracticeView> StartOver(CancellationToken stop)
    {
        await session.StartOverAsync(stop);
        return room.Show();
    }

    [HttpPost("lines")]
    public PracticeView Say(PracticeWords words)
    {
        string person = words.Person ?? string.Empty;
        string text = words.Text ?? string.Empty;
        session.Say(person, text, words.IsForTheAgent);
        return room.Show();
    }

    [HttpPost("questions/{id:guid}")]
    public PracticeView Answer(Guid id, PracticeAnswer answer)
    {
        answers.Give(id, answer);
        return room.Show();
    }
}
