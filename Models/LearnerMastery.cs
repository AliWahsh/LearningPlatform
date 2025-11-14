using System;
using System.Collections.Generic;

namespace Milestone3WebApp.Models;

public partial class LearnerMastery
{
    public int QuestId { get; set; }

    public int LearnerId { get; set; }

    public string? CompletionStatus { get; set; }

    public virtual Learner Learner { get; set; } = null!;

    public virtual Quest Quest { get; set; } = null!;
}
