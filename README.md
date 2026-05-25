# Petz Thumbnailers
A modification of [Prism Mirror Lens' PetzThumbnails](https://github.com/mnemoli/PetzThumbnails) for linux.

## Prerequisites
This program requires `mono` and `libgdiplus` to be installed on your system.

**Ubuntu and Debian** have instructions on how to install mono [on mono's official website](https://www.mono-project.com/download/stable/#download-lin-debian). \
After installing `mono-complete`, use `sudo apt install libgdiplus` to install libgdiplus.

On **Arch** you can just install the `mono` and `libgdiplus` packages.

## Installing
1. Download the latest release from [the releases page](https://github.com/Draconizations/PetzThumbnailer/releases).
2. Unzip it and put the folder named `petz-thumbnailer` in `/usr/local/bin`. \
    You will need root permissions for this! `sudo mv petz-thumbnailer /usr/local/bin/` should do the trick. Make sure you use the correct path for `petz-thumbnailer`.
3. Grab all the files *within* the `thumbnailers` folder, and put them in `~/.local/share/thumbnailers`.
4. Clear your thumbnails folder `rm -r ~/.cache/thumbnails/*`
5. **IF YOU USE NAUTILUS** (default on ubuntu and gnome), **READ THE NEXT SECTION**.
6. Navigate to a pet file and check if the thumbnails are loading!

## Nautilus
Nautilus sandboxes the thumbnailer calls, and this thumbnailer does not play nice with that.

Move the file called `bwrap` to `/usr/local/bin` as well. The only thing this does is mount a necessary folder when `PetzThumbnailer.exe` is called by Nautilus.

## Troubleshooting
I am not smart enough to explain this myself, but [this AskUbuntu answer](https://askubuntu.com/a/1368911) goes into excellent detail on how to troubleshoot various issues.

If you are still having trouble, please open an issue and **include the relevant debug logs**!
