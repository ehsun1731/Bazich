using BGame.Entities.Gamenets;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetWorkSchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleServiceTests : BusinessIntegrationTest
{
    private readonly GamenetWorkScheduleService _sut;

    public GamenetWorkScheduleServiceTests()
    {
        _sut = GamenetWorkScheduleServiceFactory.Generate(SetupContext);
    }
    [Fact]
    public async Task Delete_should_delete_gamenetWorkSchedule_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var workSchedule2 = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule2);
        
        await _sut.Delete(workSchedule.Id);
        
        var result = ReadContext.Set<Gamenet>()
            .Include(_=>_.GamenetWorkSchedules)
            .FirstOrDefault(_ => _.Id == gamenet.Id);
        
        result!.GamenetWorkSchedules.Should().ContainSingle(ws =>
            ws.Id == workSchedule2.Id);
        result.GamenetWorkSchedules.Should().NotContain(ws => 
            ws.Id == workSchedule.Id);
        }

    [Fact]
    public async Task
        Delete_throw_GamenetWorkScheduleNotFoundException_if_workSchedule_does_not_exist()
    {
        var workScheduleId = -1;
        
         var result = async () => await _sut.Delete(workScheduleId);
        
        await result.Should()
            .ThrowExactlyAsync<GamenetWorkScheduleNotFoundException>();
    }

    [Fact]
    public async Task Add_should_add_gamenetWorkSchedule_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        
        await _sut.Add(gamenet.Id);
        
        var actual = ReadContext.Set<Gamenet>()
            .Include(_ => _.GamenetWorkSchedules)
            .FirstOrDefault(_ => _.Id == gamenet.Id);
        
        actual!.GamenetWorkSchedules.Should().HaveCount(1);
        actual.GamenetWorkSchedules.Should().ContainSingle(_ => _.GamenetId == gamenet.Id);
    }

    [Fact]
    public async Task
        Add_should_throw_GamenetNotFoundException_when_gamenet_does_not_exist()
    {
        var gamenetId = -1;
        
        var result = async () => await _sut.Add(gamenetId);
        
        await result.Should()
            .ThrowExactlyAsync<GamenetNotFoundException>();
        
    }
}