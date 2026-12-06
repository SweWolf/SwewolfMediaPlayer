# Fade on pause, stop and close: plan

Status: built 2026-12-06 (the plan was revised the same day); in `MediaPlayerForm.Fade.cs`. Not yet tested by ear by the user, so the
durations (250 / 150 ms), the curve and the track-switch default are still to be judged. Not covered: switching tunes in a SID file,
and a CD track change (no fade there).

Tested 2026-12-06 in a scratch build with a tone file and a video, driven by media-key messages (the fade log lines are in
`open-timing.log`): pause, resume, Play during a fade-out (turns around), Stop then Play during the fade, Stop and Play again,
close, track switch from a second launch, video with "Fade for video too" on and off, and the Control Panel check box and the
Settings group (screenshots). Not tested: the Settings master switch changing a running player's check box (on activation), a hung stop
during a fade, muted, slider moved during a fade, IPTV channel switch, playlist Next/Previous.

## Idea

A hard cut in the middle of a sound is abrupt and can click. When the user pauses, stops or closes the player, the sound
is faded out over a very short time (0.25 s), and a resume after a pause fades in. A new start (a new song or file, or
Play after Stop) does not fade in. It is a matter of the cut, not of the button, so every way of triggering it behaves
the same.

## Research summary (2026-12-06)

- VLC, foobar2000 and most others cut immediately. Users ask for a fade in the VLC forum and tracker and in a Head-Fi thread.
- Amarok has fade-out on pause and on stop (separate settings). Winamp had "Audio Stop With Fade". Plex uses a very brief
  fade to avoid pops and cannot turn it off.
- Fade-in on resume is less common but is the natural counterpart to the fade-out.
- Crossfade between tracks is a different feature and is not part of this.

## Decisions (the user, 2026-12-06)

- **On by default.** A user who sees it learns that a setting exists; a user who never sees it never learns about it.
- **Applies everywhere the action comes from:** buttons, keyboard, media keys, menus, the pipe/command line (one code path).
- **Fade-out on pause, stop and close.** Closing the app is included: the window waits for the fade, then closes.
- **Fade-in on resume after a pause** (confirmed). **No fade-in when starting** (a new song or file, or Play after Stop):
  it starts at full volume.
- **Press Play during a fade-out:** no restart; the volume turns around smoothly from its current level.
- **No fade needed for:** frame stepping (no sound), seeking and the Trim preview (they already have their own volume handling).
- **Durations are hard-coded** (named constants, easy to change later): fade-out 250 ms, fade-in about 150 ms. Tuned once by
  ear. Not user settings, to keep the settings few.
- **Video is included by default** (the user considered a hard cut for movies and a fade for music videos, then chose
  on-by-default for video too and will test it). The "Fade for video too" setting lets anyone limit the fade to audio.

## Update 2026-12-06: the lengths became settings

The user tested the fade, kept it, and asked for the lengths to be configurable, separately for out and in: Short / Medium / Long
in the Settings Fade group (`FadeOutLength`, `FadeInLength`). Out: 0.25 / 0.6 / 1 s. In: 0.15 / 0.5 / 1 s. Medium is the default for both (the user's
choice after testing: Short, the old values, was barely noticeable). The times are the arrays `FadeOutTimesMs` and `FadeInTimesMs` in `MediaPlayerForm.Fade.cs`. This replaces "durations are
hard-coded" below. Not tested in a running player yet (the Settings window was checked).

## Settings

The master switch is the **same setting in two places**, bound to one stored value, so both controls always agree.

**Control Panel** (quick access):

| Control | Default | Notes |
|---|---|---|
| Fade on pause, stop and resume | on | the master switch. Short label; the tooltip says it is a short fade-out when pausing or stopping and a short fade-in when resuming |

**Settings window**, a new group "Fade":

| Control | Default | Notes |
|---|---|---|
| Fade on pause, stop and resume | on | the same master switch as in the Control Panel, so it can be found even by someone who never opens the Control Panel |
| Fade when closing the window | on | wait for the fade, then close |
| Fade when switching tracks | off (to be decided after testing) | Next, Previous and the automatic move to the next file in a playlist; the fade delays the next track. A track that ends naturally has nothing to fade |
| Fade when switching channels | off | channel zapping should feel instant |
| Fade for video too | on | untick for audio only |

The four detail options are enabled only while the master switch is on.

Wording: US spelling, sentence case, tooltips that say what the control does. Add a section to `docs/help.md`
and rebuild `help.html` (`docs/build-help.cmd`) in the same commit.

**Settings window: Cancel.** If the master switch is changed in Settings and the user presses Cancel, the Control Panel
and the stored value must go back to what they were. Apply the change on OK only, and keep the Control Panel in step
when the Settings window closes.

## How it works

- `player.Volume` is LibVLC's own gain, not the Windows volume. A UI timer (about 10 to 15 ms) ramps it from
  the slider value (`trkVolume.Value`) to 0 and back. The Trim preview already scales the volume like this
  (`PreviewVolumeFactor` in `MediaPlayerForm.Trim.cs`), so the pattern exists in the code base.
- Use a **curved ramp**, not a linear one (loudness is perceived roughly logarithmically; a linear ramp sounds like it
  drops fast at the end). Start with a squared or cubic curve and judge by ear.
- One small self-contained fade engine (a class, for example `VolumeFader`) with a target level, a start level and a
  duration. It always starts from the **current** level, which gives the smooth turn-around for free, and it
  handles pause, stop, resume and close the same way.
- **Pause:** fade out, then `Pause`. **Resume:** set the volume to 0, `Play`, fade in to the slider value.
- **Stop:** fade out, then the existing `StopPlayerTask` (its 6 s timeout is untouched), then restore the volume
  to the slider value *after* the stop, so the next start is not silent.
- **Close:** `FormClosing` is canceled once, the fade runs, then the form closes for real. A guard flag stops it from
  looping. This includes Close Player and the command-line case where the whole app quits.
- A small helper decides whether a fade applies: master switch on, the action's own option (close, track switch,
  channel switch) on, and "video too" on if a video is playing.

## Traps to handle

1. **Stuck at zero.** Any interruption (new Play, new file, channel change, window closing, an error, a hung stream)
   must put the volume back to the slider value. Test every path. This is the main risk.
2. **The user moves the volume slider or presses mute during a fade.** The slider wins: cancel the fade and apply the slider value.
3. **Streams that cannot pause** (live IPTV): fade, then stop instead of pause, as the player does today.
4. **Nothing playing, or video without audio:** no delay at all. Only wait for a fade if audio is actually playing.
5. **Visualization mode** (`MediaPlayerForm.Visualization.cs` sets the volume): make sure it does not fight the fader.
6. **Rapid repeated pause/resume presses:** each press reverses the current ramp, never queues.
7. **Close while the stop is hung:** the fade must not add to the existing close/abandon logic; keep the total wait bounded.
8. **Master switch in two places:** one stored value; Cancel in Settings must not leave the Control Panel changed.

## Test plan

- Music file, video file, DVD, IPTV channel, SID file (if it plays through the same path).
- Pause/resume by button, space key, media key and menu; Stop by all of them; close by X, Alt+F4, Close Player, and a
  launch with a file argument.
- Press Play in the middle of the fade-out, and Pause in the middle of the fade-in.
- Move the volume slider and mute during a fade.
- Each detail option on and off (close, track switch, channel switch, video too); master off: behavior identical to
  today (instant).
- Master switch in the Control Panel and in Settings stay in step; Cancel in Settings.
- Listen test of the curve and of the two durations; adjust before release. Decide the track-switch default after testing.
- After each test the volume must equal the slider value.

## Order of work

1. `VolumeFader` class and its settings keys (with defaults).
2. Pause/resume/stop through the fader.
3. Close with the fade.
4. Control Panel master switch and the "Fade" group in Settings, with tooltips.
5. Listening tests, tune the durations, decide the track-switch default.
6. `help.md` + `help.html`, README line at the next release.

Needs a Release build before the user can see it (the user builds the hobby apps himself).
When this works, mention it for the sibling apps that play audio (none decided).

## Separate follow-up: tabbed Settings window

The Settings window is getting tall and scrolls. Convert it to tabs, like SwewolfFileExplorer's settings. This is its own
task, not part of the fade work: it touches every setting and has its own regression risk. Order: build the fade group in
the current window first, then do the tab conversion (the group moves over as it is). Before planning it, look at how the
explorer builds its tabs, so the two apps stay consistent.
