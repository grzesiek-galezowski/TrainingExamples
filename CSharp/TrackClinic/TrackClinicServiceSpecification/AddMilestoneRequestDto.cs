using System.Collections.Immutable;

namespace TrackClinicServiceSpecification;

public record AddMilestoneRequestDto(string Title, ImmutableList<string> ActivityNames);