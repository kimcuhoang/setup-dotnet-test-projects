namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpointGroup
{
    /// <summary>The group this one sits in, or <c>null</c> for a group that sits at the root.</summary>
    ISliceEndpointGroup? Parent => null;

    /// <summary>The prefix, relative to <see cref="Parent"/>.</summary>
    string Prefix { get; }

    /// <summary>Joins the prefixes of the group's parents and the group's own prefix, outermost first.</summary>
    string FullPrefix() => Parent is { } parent ? parent.FullPrefix() + Prefix : Prefix;

    /// <summary>Sets conventions, authorization or filters on the group's builder.</summary>
    void Configure(RouteGroupBuilder group) { }
}