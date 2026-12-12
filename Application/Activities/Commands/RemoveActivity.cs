using System;
using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class RemoveActivity
{
    public class Command : IRequest<string>
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDbContext context) : IRequestHandler<Command, string>
    {
        public async Task<string> Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([request.Id], cancellationToken)
                ?? throw new Exception("Activity Not Found");

            context.Remove(activity);
            await context.SaveChangesAsync(cancellationToken);
            return activity.Id;
        }
    }
}
