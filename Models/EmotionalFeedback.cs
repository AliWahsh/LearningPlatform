using System;
using System.Collections.Generic;

namespace Milestone3WebApp.Models;

public partial class EmotionalFeedback
{
    public int FeedbackId { get; set; }

    public int? LearnerId { get; set; }

    public int? ActivityId { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? EmotionalState { get; set; }

    public virtual LearningActivity? Activity { get; set; }

    public virtual ICollection<EmotionalfeedbackReview> EmotionalfeedbackReviews { get; set; } = new List<EmotionalfeedbackReview>();

    public virtual Learner? Learner { get; set; }
}
