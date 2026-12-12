using System;
using Application.Activities.Commands;
using Application.Activities.Queries;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

public class ActivitiesController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await Mediator.Send(new GetActivityList.Query());
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Activity>> GetActivity(string Id)
    {
        return await Mediator.Send(new GetActivityDetails.Query { Id = Id });
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command { Activity = activity });
    }

    [HttpPut]
    public async Task<ActionResult<Activity>> UpdateActivity(Activity activity)
    {
        return await Mediator.Send(new UpdateActivity.Command { Activity = activity });
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<string>> RemoveActivity(string Id)
    {
        return await Mediator.Send(new RemoveActivity.Command { Id = Id });
    }
}
