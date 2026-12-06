# SweWolf Media Player Help

SweWolf Media Player plays video, music, DVDs, audio CDs, playlists and live TV channels. It
remembers where you stopped, lets you step through a video one frame at a time, and saves any
frame as a picture.

## Contents

- [Getting Started](#getting-started)
- [The Main Window](#the-main-window)
- [The Player Window](#the-player-window)
  - [The Control Bar](#the-control-bar)
  - [The Right-Click Menu](#the-right-click-menu)
  - [Full Screen](#full-screen)
  - [When the Media File Ends](#when-the-media-file-ends)
  - [Fading the Sound](#fading-the-sound)
- [Frame Stepping and Saving Frames](#frame-stepping-and-saving-frames)
- [Trim, Remove and Split](#trim-remove-and-split)
- [Resuming Where You Stopped](#resuming-where-you-stopped)
- [Audio, Video and Subtitle Tracks](#audio-video-and-subtitle-tracks)
- [Chapters](#chapters)
- [Playback Speed](#playback-speed)
- [Music](#music)
- [Playlists](#playlists)
- [DVDs and Audio CDs](#dvds-and-audio-cds)
- [Live TV Channels (IPTV)](#live-tv-channels-iptv)
  - [Local Lists](#local-lists)
  - [The Channel List](#the-channel-list)
  - [Check Channels](#check-channels)
  - [Recording a Channel](#recording-a-channel)
  - [My Recordings and Unfinished Recordings](#my-recordings-and-unfinished-recordings)
- [Bookmarks](#bookmarks)
- [Settings](#settings)
- [Create Shortcut](#create-shortcut)
- [Command Line](#command-line)
- [Keyboard Shortcuts](#keyboard-shortcuts)
- [Where the Program Keeps Its Files](#where-the-program-keeps-its-files)
- [Troubleshooting](#troubleshooting)

## Getting Started

### What You Need

- Windows 10 or Windows 11.
- **FFmpeg** is optional. Download it from [ffmpeg.org](https://ffmpeg.org/download.html) and
  either put `ffmpeg.exe` in the same folder as the player, or install it so that it is on the
  system PATH. Without FFmpeg the player still plays everything, but these features do not work:
  the thumbnail previews on the seek bar, saving the very last frame of a video, and recording a
  live TV channel. The player tells you once, the first time it starts, if FFmpeg is missing.
- **VLC media player** is optional, and only needed for SID music (Commodore 64). See
  [Music](#music).

### Your First Video

1. Click **Browse...** and choose a video or music file, or drag a file into the main window.
2. Click **Open**. The player window opens and the file starts playing.

You can also start a file from Windows with **Open with**, or from SweWolf File Explorer.

## The Main Window

The main window is where you choose what to play.

- **Media File**: the file or web address to play. Type or paste it, click **Browse...**, or drag
  a file here. A web address can be a stream, or a list of channels (`.m3u` or `.m3u8`).
- **Open**: opens the player window and plays it.

The menus:

- **Tools > Settings**: the program's options. See [Settings](#settings).
- **Tools > Create Shortcut...**: see [Create Shortcut](#create-shortcut).
- **Media > Open DVD/CD**: plays the DVD or audio CD in the drive. See
  [DVDs and Audio CDs](#dvds-and-audio-cds).
- **Media > Recent Media Files**: the last nine files you opened, with **Clear List** (it asks
  first). Only the list is cleared, not the files.
- **Media > Play Media Files Automatically** (new in version 1.1.0): with the check mark a file you open here
  starts to play by itself. Without it the player stops on the first picture until you press Play.
- **Media > Always Play from Start** (new in version 1.1.0): a file you open here always starts from the
  beginning, without the question about continuing where you stopped. Where you stop is still
  remembered.
  Neither setting applies to a file that another program starts or that is given on the command
  line: such a file always plays (add `--start-paused` to stop it) and still asks about resuming.
- **IPTV**: the live TV channel lists (iptv-org, Free-TV and your own), the **List Manager** and
  your **Local Lists**. See [Live TV Channels (IPTV)](#live-tv-channels-iptv).
- **My Recordings** and **Unfinished Recordings**: they appear when there is something to show.
  See [My Recordings and Unfinished Recordings](#my-recordings-and-unfinished-recordings).
- **Help**: this help (F1) and **About**.
- **New Version Available**: appears at the right end of the menu bar when a newer version has
  been released. Click it to open the download page.

## The Player Window

The player window shows the picture on top and the control bar at the bottom. For music it shows
the cover picture instead of a video.

Double-click the video to switch to full screen and back. The mouse pointer disappears over the
video when you have not moved it for a moment.

### The Control Bar

From left to right, the buttons you will normally use:

- **Play/Pause** (Space): plays, or pauses. While a video is paused you can step frame by frame.
- **Stop**: stops and goes back to the beginning.
- **Skip Back** and **Skip Ahead**: shown for files you can jump around in. A click jumps 1 minute in a video and 30 seconds in a music file. In a video you can also hold the button down: after half a second **Skip Ahead** plays the video at 10x speed without sound, and **Skip Back** rewinds in quick jumps (the speed box shows 10x or -10x). When you let go, the speed and sound are as they were, and a video that was paused is paused again. In a music file, holding the button plays half a second of normal sound, jumps 5 seconds ahead (or back), and repeats, so you hear where you are; paused music plays while you hold and is paused again when you let go.
- **Previous** and **Next**: shown for files with several tunes, for a playlist, and for the
  playlist of SweWolf File Explorer (Page Up and Page Down).
- **Record**: shown for live TV channels. See [Recording a Channel](#recording-a-channel).
- **Save Frame** (S): saves the picture on screen as a PNG file.
- **Add Bookmark** (Ctrl+D): see [Bookmarks](#bookmarks).
- **Mute** (M) and the **volume** slider.
- The **seek bar**, with the time. Click or drag it to jump. Point at it to see a small picture of
  that moment (needs FFmpeg; turn it off in the settings).
- The **speed box**: see [Playback Speed](#playback-speed).
- **More Options**: the same menu as the right-click menu.

### The Right-Click Menu

Right-click the video or the control bar. Which items you see depends on the file:

- **Audio Track**, **Video Track**, **Subtitle Track** and **Use Default Tracks**. See
  [Audio, Video and Subtitle Tracks](#audio-video-and-subtitle-tracks).
- **Chapters**, for files that have them.
- **Tune**, for files with several tunes.
- **Quality**, for live channels that offer several qualities.
- **Aspect Ratio** (new in version 1.1.0): forces a shape for the picture (**Default**, 16:9, 4:3, 16:10, 21:9,
  5:4, 1:1). It helps when a stream sends a stretched picture, for example 4:3 sent as 16:9.
  **Default** is what the file or stream says. The choice is not remembered: every new file or
  channel starts with **Default**. Press **A** to step through the shapes.
- **Show Trim/Remove/Split** (new in version 1.1.0): see [Trim, Remove and Split](#trim-remove-and-split).
- **Visualization**, for music: moving graphics instead of the cover picture. Press **Esc** to turn
  it off. It is not remembered: a new player window starts without one.
- **Control Panel**: shows the **Control Panel** under the control bar.

Right-click the **Save Frame** button for **Set as Preview Picture...**, **Save Without Asking
for a Folder** and **Open Folder**.

### Full Screen

Press **F** (or **Alt+Enter**, or double-click the video). Move the mouse to the bottom edge to
show the control bar, and to the top edge to show the title bar with a close button. Press **Esc**
to leave full screen.

In **Tools > Settings** you can choose to open every video in full screen. Music never opens in
full screen.

### When the Media File Ends

The **Control Panel** has a drop-down, **When the Media File Ends** (for a playlist it says **When
the Playlist Ends**). The choices are:

- **Show the Last Frame**: the video stays on its last picture. This is the default.
- **Show a Black Screen**.
- **Repeat**: starts again from the beginning (for a playlist, from the first item).
- **Close Player**: closes the window.

The choice is remembered. A player that was started with a file (for example from SweWolf File
Explorer) always closes at the end, and does not save that choice.

### Fading the Sound

(new in version 1.2.0) So that the sound does not stop with a hard cut, the player fades it for a
very short time:

- **Pause**, **Stop** and closing the window fade the sound out (about a quarter of a second).
- **Play** after a **Pause** fades the sound in (a little faster).
- Starting something new never fades in: a new file, or **Play** after **Stop**, starts at full
  volume.

It works the same from the buttons, the keyboard and the media keys. If you press **Play** while a
**Pause** or **Stop** is still fading out, the sound turns around from where it is and the
playback goes on.

The **Control Panel** has a check box, **Fade on pause, stop and resume**, to turn it all on or off. It is on by
default. The same check box is in **Tools > Settings** (tab **Fade**), which also lets you choose
when the fade is used: when closing the window, when switching tracks (Next, Previous, or another
file from a playlist or SweWolf File Explorer), when switching channels, and for video, and how long
the fade-out and the fade-in take (**Short**, **Medium** or **Long**). Moving the volume slider
during a fade ends it, and the slider decides. There is no fade while the sound is muted.

Right-click the check box and choose **Settings** to open the Fade settings at once. Only the **Fade**
tab can be used then; the other tabs are greyed out.

## Frame Stepping and Saving Frames

While a video is **paused**, press **Right** to go one frame forward and **Left** to go one frame
back. While a music file is paused, a step (Left, Right or the mouse wheel) is half a second: the first step goes to the next whole half second.

While the player is paused, the time next to the seek bar shows decimals when you point at it, after a step or a jump (until you press Play), and while the Trim group box is open. A video shows three decimals for the position and a music file one; the length then shows one decimal.

**Save Frame** (S, or the camera button) saves the picture you see as a PNG file. A Save As window
asks for the file name; it starts in the folder you chose in **Tools > Settings** (the Windows
Pictures folder by default). Right-click the button and choose **Save Without Asking for a
Folder** to skip the question and save with a ready-made name.

At the very end of a video, **Save Frame** saves the real last frame of the file. This needs
FFmpeg.

### Exact Frame Stepping

*(New in version 1.1.0.)* VLC cannot say which frame it shows, so stepping with VLC can land a frame or two away from the
expected one, and the time shown is an estimate. The **Control Panel** (right-click menu >
**Control Panel**) has a drop-down, **Frame Stepping when Paused**:

- **Exact (FFmpeg)**: FFmpeg decodes the frames around the position, so every frame is the one
  whose time is shown. This is the default when FFmpeg is found. The same exact time is used by
  Save Frame, the seek bar and the **Now** buttons of the Trim/Remove/Split box.
- **Normal (VLC)**: steps with VLC, as before.

The choice is not remembered. Exact stepping is for video files only: not for music, GIF
pictures, DVDs or streams, and it needs FFmpeg.

**Set as Preview Picture...** (right-click the Save Frame button) saves the frame as a PNG file
named after the video with `-poster` added (for example `My Video-poster.png`), in the same
folder as the video, as a preview picture for it.

## Trim, Remove and Split

*(New in version 1.1.0.)* Cut a video or an audio file without leaving the player. This needs the sibling program **SweWolf
Split Media Files**, which does the cutting: the player looks for it next to itself, or in a folder
`SplitMediaFiles` beside the player's folder. Without it the item is not shown. It is also not shown
for web addresses, GIF or WebP pictures and DVDs.

Right-click the control bar and choose **Show Trim/Remove/Split**. The group box opens under the
control bar. The drop-down at its start chooses what to do:

- **Trim** keeps the part between **Start at** and **End at**. **Fade in (s)** and **Fade out (s)**
  fade the picture and sound at the start and the end.
- **Remove** cuts out the part between **Remove From** and **Remove To**, and joins what is left.
  Both times are needed.
- **Split** cuts the file at one or two times, **Split at**, into two or three files. There are
  no fades.

Type the times, or click **Now** to take the player's position. The two small buttons next to the
boxes jump to the previous or the next time you have typed. The seek bar shows what will happen:
triangles for split cuts, a shaded band for the part that Trim keeps or Remove cuts out.

- **Preview** plays the result from where the seek bar is, with the fades. **Quick Preview** plays
  only the places where something happens, a few seconds around each. When you split, the preview
  pauses at every cut.
- **Fine Tune** moves the time in the boxes that is nearest to the seek bar to the closest scene
  change within 3 seconds, so a cut falls on a change of picture. It needs FFmpeg.
- **Start** does it. For **Trim** and **Remove** the player asks: **Replace the File** (the cut
  file takes the place of this file, and the original is moved to a subfolder named `_old`, hidden
  by default) or **Save as a New File** (SweWolf Split Media Files opens with the values filled in,
  and you choose the name). For **Split** the choices are **Split Now** (the files are made next to
  the original, named "part1", "part2" and so on) and **Open in SplitMediaFiles**.

While the box is open the video stays on its last frame at the end. The small X in its corner
closes the box. It is not remembered: the player starts without it, unless you use `--edit` (see
[Command Line](#command-line)).

## Resuming Where You Stopped

The player remembers where you stopped in every video, and offers to continue the next time you
open it. A video counts as watched after it has played for a minute or to its end, so SweWolf File
Explorer can mark it too. The positions are kept in the library file that SweWolf File Explorer
shares.

In **Tools > Settings > Resume**:

- **Resume Video Files**: **Yes** continues at once, **Ask** asks first (and chooses Yes after 10
  seconds if you do not touch the mouse or the keyboard), **No** always starts from the beginning
  and remembers nothing.
- **Move the Resume Point Back by**: the saved position is this many seconds before where you
  stopped, so you see a little of what came before. Use 0 for the exact point.
- **Resume Audio Files**: also remember songs, podcasts and audio books, but only files that are
  at least the number of minutes given in **Only if the File Is at Least**. **When Opening an
  Audio File** works like **Resume Video Files**.

## Audio, Video and Subtitle Tracks

Many files hold several audio languages, video angles or subtitles. Choose them in the
right-click menu. Press **C** to turn the subtitles on or off.

The player **remembers your choice for each file**, and uses it the next time the file opens.
**Use Default Tracks** forgets the choice for that file.

In **Tools > Settings > Player**:

- **Turn On Subtitles When a Video Opens**: shows the subtitles of a video the first time you
  open it. Your own choice for a video is used instead.
- **Show Track Menus Only When There Is a Choice**: hides the track menus for files that have
  nothing to choose between. When it is off, the three menus are always shown and are greyed out
  when the file has none.

## Chapters

For a file that has chapters, press **N** for the next chapter and **P** for the previous one, or
use the **Chapters** menu. The menu does not appear for files without chapters.

## Playback Speed

The speed box left of the time shows the speed. Click its arrows or use the mouse wheel over it
to step through the speeds, or press **+** and **-** (also **]** and **[**). **Backspace** goes
back to normal speed.

The speed is not remembered: every new file starts at normal speed. The box is off for files you
cannot jump in, such as live streams and SID music.

## Music

Music files show their cover picture, taken from the file's tags or from a picture in the same
folder. In **Tools > Settings > Player**, **Cover Picture Size for Music Files** chooses
**Medium** or **Maximum**.

A picture in the folder can be a JPEG, PNG, GIF, BMP, TIFF or WebP picture. WebP pictures are read
with FFmpeg: if FFmpeg is not installed, they are not shown.

Files with several tunes (SID music, Commodore 64) get **Previous** and **Next** buttons
(Page Up and Page Down), the **Tune** menu, and a list of the tunes beside the picture. When a
tune has played to its known length, the next one starts by itself after 3 seconds. In
**Tools > Settings**, **Side of the Tune and Channel Lists** puts the list on the left or on the
right, and **Look of the Previous and Next Buttons** chooses a modern or a classic look.

At the bottom of the tune list (and of a playlist, see [Playlists](#playlists)) is the check box
**Continuous Play**. It is on whenever a player window opens (it is not a setting). Turn it off if
you only want to hear the tune you chose: when it has ended, the player stops instead of going on
to the next one.

**SID music needs VLC media player.** The first time you open a SID file, the player copies the
SID plugin from your own VLC installation. If VLC is not installed, the player tells you so.
Install [VLC](https://www.videolan.org/vlc/) and open the file again.

## Playlists

Open an `.m3u` or `.m3u8` playlist of files on your disks in the **Media File** box, like any
other file. The items play one after the other, and the list is shown beside the picture. Click a
row to jump to it. Press **F8** to hide or show the list.

If an item cannot be played because it is missing or damaged, a message in the video area says
which file and why, counts down, and then the next item starts. **Skip Now** and the **Next**
button do not wait. In **Tools > Settings**, **Seconds to Show a Playlist Error** sets the
countdown (10 seconds by default). If every item in the list fails, the list is not repeated.

The check box **Continuous Play** at the bottom of the list is on whenever a player window opens
(it is not a setting). Turn it off to play only the item you chose: when it has ended, the player
does not go on to the next one. It is not shown for a list of live channels.

At the end of the list, **When the Playlist Ends** decides what happens (see
[When the Media File Ends](#when-the-media-file-ends)).

## DVDs and Audio CDs

**Media > Open DVD/CD** plays the DVD in the drive, with its menus, or the audio CD from the first
track to the last. You can also give the player a DVD drive or folder, such as `E:\`.

- With a **DVD**, the mouse works in the picture. Up, Down and Enter move in the disc menu, and
  **D** opens the main menu of the disc.
- With an **audio CD**, the artist, title, album and cover picture are looked up from MusicBrainz
  and the Cover Art Archive. Only the disc's fingerprint is sent. What was found is kept on your
  computer, so a disc you have played before is known at once, also without internet.

## Live TV Channels (IPTV)

The top of the **IPTV** menu has one item for each channel list (the choice of lists is new in
version 1.1.0; before, there was only iptv-org). The player comes with two free
public lists of TV channels on the internet: [iptv-org](https://github.com/iptv-org/iptv) (over
11,000 channels) and [Free-TV](https://github.com/Free-TV/IPTV) (a smaller, curated list). Click a
list to open it. The channels are streamed from their owners. Some of them stop working or change
over time.

**IPTV > List Manager** (new in version 1.1.0) opens the IPTV List Manager window. Select a list and use the buttons beside it:
**Open** (a double-click does the same), **Check Channels** and **Reset Channel List...**. Under
the list, **Add** adds your own list (a name and a web address that starts with `http://` or
`https://`, for example the address of an `.m3u` file), **Change** and **Remove** work on the
selected list, and **Restore Public Lists** brings back iptv-org and Free-TV. Changes are saved at
once. Favorites, hidden channels and the results of **Check Channels** are kept by the address of
the channel, so they are shared by all lists: a channel you hide in one list is hidden in the others
too.

### Local Lists

*(New in version 1.1.0.)* **IPTV > Local Lists** is the last item of the menu. It lists the channel lists you have saved as
`.m3u` or `.m3u8` files in your own folder, in alphabetical order. Choose the folder in **Tools >
Settings > Folders > Folder for Saved IPTV Lists**. The item only appears when a folder is
chosen, and it is greyed out when the folder has no lists. The folder is read when the program
starts and again when the settings are closed with OK.

### The Channel List

The list is shown beside the picture (press **F8** to hide or show it). Each row has the logo of
the channel, its name and its group. Click a row to play it.

- The **text box** filters by name. Every word you type must be in the name.
- The **drop-down** narrows the list to one group. It also holds **Favorites**, **Recently
  Watched** (the last 10 channels that really played) and **Hidden Channels**.
- Right-click a channel for **Add to Favorites**, **Hide Channel** and **Copy Stream Address**. A
  gold star marks a favorite.
- Press **Up** or **Down** to change channel, and **Delete** to hide the channel that plays. Turn
  on **Scroll Lock** if you want Up and Down to scroll the list without changing channel.
- Point at a row to see when the channel last worked, or since when it does not.
- After a channel has failed three times in a row, the player offers to hide it.
- Choose **Quality** in the right-click menu if a channel offers several. **Auto** is the default;
  the others are **Highest**, **Lowest**, or a fixed top height such as 720p. The label left of
  **LIVE** shows the picture size that plays now, for example "Auto 720p".

**Reset Channel List...** (in the IPTV List Manager window) forgets the channels that the list owner has
removed from the selected list but that were kept here, and loads the list again as it is on the
web now. It asks first.

### Check Channels

**Check Channels** (in the IPTV List Manager window, **IPTV > List Manager**) goes through the whole selected
list in the background and asks every channel whether it answers. The result is shown when you
point at a channel. A big list, such as iptv-org with over 11,000 channels, can take a long time.
You can stop it at any moment and continue later, and the IPTV List Manager window can be closed while it
runs. A channel that is in two lists and was checked in one of them is skipped in the other for 24
hours.

The next run skips the channels that already have a result from the last 24 hours (a check box
asks for all of them). Hidden channels, channels marked "[Geo-blocked]" and addresses that are not
`http` or `https` are skipped. If many channels in a row fail, the internet connection is tested,
and the check stops when it is down, so nothing is wrongly marked as failing.

After a run, **Hide Long-Failing Channels** hides the channels that have failed for 14 days or
more. **Check the Hidden Channels Instead** asks only the hidden channels, and afterwards offers
to bring back the ones that answer.

### Recording a Channel

Click the red **Record** button (it turns into a red square while recording). FFmpeg starts at
once and stores the stream in a file. A few seconds later you watch what is being stored; **Pause**
only pauses what you see, the recording goes on. Short interruptions may occur.

Click the button again, or **Stop**, to end the recording. A Save As window asks for the name of
the MP4 file (the channel and the time are suggested). If you cancel, the player asks whether to
discard the recording. Recording needs FFmpeg. The quality cannot be changed while recording.

### My Recordings and Unfinished Recordings

**My Recordings** appears in the main window after your first recording. It lists the latest nine
recordings, newest first, and **All Recordings**, a window with the whole list. There you can
**Play**, **Open Folder**, **Find File** (if the file was moved or renamed), **Copy Source
Address** and **Remove from List** (the file stays).

**Unfinished Recordings** appears if the player or the computer stopped while recording. The
recording up to that moment is kept. Choose **Recover** to turn it into an MP4 file, **Play** to
watch it as it is, or **Discard** (asks first; the file goes to the Recycle Bin).

## Bookmarks

**Add Bookmark** (Ctrl+D) saves a bookmark to the current spot in the video, in the Bookmarks
folder of SweWolf File Explorer. It shows at the top of the explorer's folder tree, and opens the
video at that point.

The player itself has no list of bookmarks: you see and open them in SweWolf File Explorer. If it is
not installed, the first bookmark you make is followed by a message that says where the bookmark was
saved, with an offer to open the page of SweWolf File Explorer on GitHub. In another file explorer a
bookmark of a video opens the video from the beginning.

## Settings

**Tools > Settings** has five tabs: **Player**, **Resume**, **Fade**, **Folders** and **Updates**.

### Player

- **Start Player in Full Screen Mode for Video Files**: every video opens in full screen. Music
  never does.
- **Show Thumbnail Previews on the Seek Bar**: needs FFmpeg.
- **Turn On Subtitles When a Video Opens**, **Show Track Menus Only When There Is a Choice**:
  see [Audio, Video and Subtitle Tracks](#audio-video-and-subtitle-tracks).
- **Cover Picture Size for Music Files**, **Look of the Previous and Next Buttons**,
  **Side of the Tune and Channel Lists**: see [Music](#music). A player that is already open keeps
  its old look until it is opened again.
- **Seconds to Show a Playlist Error**: see [Playlists](#playlists).

### Resume

See [Resuming Where You Stopped](#resuming-where-you-stopped).

### Fade

(new in version 1.2.0) See [Fading the Sound](#fading-the-sound).

- **Fade on pause, stop and resume**: the master switch. It is the same check box as in the
  **Control Panel**. The four options below only count while it is on.
- **Fade when closing the window**: the sound fades out first, then the window closes. On by default.
- **Fade when switching tracks**: Next, Previous, or another file while something plays. Off by
  default, because the next file starts a fraction of a second later.
- **Fade when switching channels**: choosing another channel in the channel list. Off by default.
- **Fade for video too**: untick it to fade only audio files. On by default.
- **Fade-out length** and **Fade-in length**: **Short**, **Medium** or **Long**, chosen separately.
  Fading out takes 0.25, 0.6 or 1 second; fading in takes 0.15, 0.5 or 1 second. The
  default is **Medium** for both.

### Folders

**Open a Media File**

- **Default Start Folder for Browsing**: the folder where **Browse...** starts. The Windows
  Videos folder is the default. Leave it blank to start in the last folder you used, also after
  the program has been closed.
- **Folder for Saved IPTV Lists** (new in version 1.1.0): the folder with your own channel lists, shown in **IPTV >
  Local Lists**. Leave it blank if you have none.

**Saved Frames**

- **Default Folder for Saved Frames**: where the Save Frame window starts. The Windows Pictures
  folder is the default. Leave it blank to start in the folder of the video.

### Updates

- **Check for New Version at Startup**: the program asks GitHub whether a newer version has been
  released. Only the version number is compared; nothing about you is sent.

## Create Shortcut

**Tools > Create Shortcut...** adds a shortcut to the program on your **Desktop**, in the **Start
Menu (Programs)**, or in the **Send To Menu** of Windows. Choose whether it is for the current user
only or for all users (this may need administrator privileges; a Send To shortcut is always for the
current user). The shortcut points to the program that is running now.

## Command Line

Give the program a file or a web address, for example through **Open with** or a shortcut:

```
SwewolfMediaPlayer.exe "C:\Videos\My Video.mp4"
```

The player opens at once, skips the main window, plays the file and closes when it has ended. If a
player window is already open, the file is handed to that one. A file that does not exist is
reported.

Add `--start-paused` (the same switch as in VLC) to stop on the first picture until you press Play:

```
SwewolfMediaPlayer.exe --start-paused "C:\Videos\My Video.mp4"
```

Add `--edit` to open the file in edit mode: the window is maximized (not full screen), the
**Trim/Remove/Split** group box is open, the video does not start playing, and at the end of the file
the player stays on the last frame instead of closing. None of this is saved: only what you change
yourself afterward is. Edit mode needs SweWolf Split Media Files; without it the group box stays
closed. It does not apply to web addresses, GIF or WebP pictures, or DVDs.

```
SwewolfMediaPlayer.exe --edit "C:\Videos\My Video.mp4"
```

## Keyboard Shortcuts

| Key | What it does |
|-----|--------------|
| F1 | Open this help |
| Space, K, Pause | Play or pause |
| Left / Right (paused) | One frame back / forward |
| S | Save the current frame |
| F, Alt+Enter | Full screen on or off |
| Esc | Leave full screen, close a panel, or close the player |
| X | Close the player |
| M | Mute or unmute |
| C | Subtitles on or off |
| N / P | Next / previous chapter |
| + / - (or ] / [) | Faster / slower |
| Backspace | Normal speed |
| Page Up / Page Down | Previous / next tune, track or playlist item |
| F8 | Show or hide the channel list or the playlist |
| Up / Down (list shown) | Previous / next channel or playlist item. With **Scroll Lock** on, they only scroll the list |
| Delete (list shown) | Hide the channel that plays (same as **Hide Channel**); press again in the Hidden Channels group to unhide |
| A | Next aspect ratio (Default, 16:9, 4:3, 16:10, 21:9, 5:4, 1:1) |
| Ctrl+D | Add a bookmark |

A key that types a letter, such as M or X, does not act while you are typing in a text box.

## Where the Program Keeps Its Files

- **Settings, the library, recordings and logs**:
  `%AppData%\SweWolfSoftware\SwewolfMediaPlayer\`. The library file, which remembers the files you
  have opened, your resume points and your track choices, is shared with SweWolf File Explorer.
- **Caches**, such as the information about an audio CD, which the program can recreate by itself:
  `%LocalAppData%\SweWolfSoftware\`.

## Troubleshooting

**The seek bar shows no picture when I point at it.** The previews need FFmpeg, and only work for
video files. See [What You Need](#what-you-need).

**Save Frame does not save the last picture of a video.** This needs FFmpeg too.

**A SID file will not play.** SID music needs the SID plugin of VLC media player. Install VLC and
open the file again.

**A channel does not play.** Channels on the internet come and go. Try another quality, or use
**Check Channels** (**IPTV > List Manager**) to find the ones that work. A channel that has failed for a long time can
be hidden.

**A file does not play at all.** The player uses the VLC engine, which plays nearly everything. If
a file is damaged, it will not play in any player.

**I hear no sound.** Look at the **Mute** button and the volume slider. If the file has several
audio tracks, try another one in the right-click menu.

**I do not see the resume question.** The setting **Resume Video Files** may be **Yes** or **No**.
Files that are shorter than a minute never get a resume point.
