#!/usr/bin/env dotnet
// The keeper of the process. The only writer of job.json, and the only one that merges.
#:include job/*.cs
#:property PublishAot=false

const string Usage = """
    Usage: dotnet run factory/job.cs -- <command>
      queue                     what waits, what runs, what needs a human
      create <issue>            start a job for a labelled issue
      advance <job> <stage>     move a job, if the evidence is there
      merge <job>               only for you: sync, gate again, wait for CI, merge
      feedback <job> <text>     answer an escalated job and start a new round
      reject <job> <reason>     stop a waiting job
      model <job> <agent>       how to start this agent for this job
      models <issue> [<agent>=<model> ...]   show or choose the models of a request
      summary                   all jobs in one table
    """;

try
{
    if (!Directory.Exists(".git"))
        throw new Refused("run this from the main folder of the repository, not from a worktree");

    switch (args)
    {
        case ["queue"]: Commands.Queue(); break;
        case ["create", var issue]: Commands.Create(int.Parse(issue)); break;
        case ["advance", var id, var stage]: Commands.Advance(id, stage); break;
        case ["merge", var id]: Commands.Merge(id); break;
        case ["feedback", var id, var text]: Commands.Feedback(id, text); break;
        case ["reject", var id, var reason]: Commands.Reject(id, reason); break;
        case ["model", var id, var agent]: Commands.Model(id, agent); break;
        case ["models", var issue]: Commands.ShowModels(int.Parse(issue)); break;
        case ["models", var issue, .. var changes]: Commands.ChooseModels(int.Parse(issue), changes); break;
        case ["summary"]: Commands.Summary(); break;
        default: Console.WriteLine(Usage); return 2;
    }
    return 0;
}
catch (Refused refused)
{
    Console.Error.WriteLine($"REFUSED: {refused.Message}");
    return 1;
}
