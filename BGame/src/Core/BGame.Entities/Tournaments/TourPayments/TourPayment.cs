using BGame.Entities.Tournaments.TourPayments.TourPaymentStatuses;

namespace BGame.Entities.Tournaments.TourPayments;

public class TourPayment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int GamerId { get; set; }
    public int GamenetId { get; set; }
    public int TournamentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public TourPaymentStatus Status{ get; set; }
}