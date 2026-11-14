module ParryModSampleTrigger

using ..Ahorn, Maple

@mapdef Trigger "ParryMod/SampleTrigger" SampleTrigger(
    x::Integer, y::Integer, width::Integer=Maple.defaultTriggerWidth, height::Integer=Maple.defaultTriggerHeight,
    sampleProperty::Integer=0
)

const placements = Ahorn.PlacementDict(
    "Sample Trigger (ParryMod)" => Ahorn.EntityPlacement(
        SampleTrigger,
        "rectangle",
    )
)

end