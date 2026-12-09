# Changelog

What changed in Matchmaker, newest first. Only changes you can actually notice are listed:
internal and build work is deliberately left out. This file is the source for the release
notes published on the Nexus Mods page.

Entries begin on 2026-08-14, when this file was created. This repository's earlier history
was intentionally cleared, so there is nothing before that to record.

## v1.0.3 - 2026-12-03

- Fixed: Propose no longer says you are married when the game refused the marriage. Before, you could pay the dowry, see the success message and still not be married. Now no gold is taken and the message says why.
- Removed the "Bypass Marriage Restrictions" setting. The game refused those marriages anyway, so it only led to the false success above. Marriage rules now come from the game or from a spouse mod.
- When you and the candidate both lead a clan, Matchmaker tells you the game does not allow it and that a spouse mod is needed.
- With a spouse mod that lets you marry clan leaders or wanderers (such as Marry Anyone), the Exclude Clan Leaders and Exclude Wanderers filters no longer hide them.
- Marrying a clan leader costs no dowry, and the proposal window says so.
- The candidate you are looking at now has a gold edge in the list and beside their name, so you can tell who is selected.
- The Compatibility, Relation, Est. Dowry and Clan Tier boxes show their numbers larger, and their labels can now be translated.
- Mod Configuration Menu is no longer required. Without it, Matchmaker runs on its default settings.
- Matchmaker now writes a log for each game start in Configs\ModLogs\Matchmaker and keeps the latest 5.
- Fixed: Your old settings folder is now removed after its settings are moved, even when it is read-only.

## v1.0.2 - 2026-12-01

- Propose takes the dowry only after the marriage goes through, so a marriage that fails no longer costs you gold.
- Fixed: On Steam, GOG and Epic, Matchmaker now keeps its settings and logs in the game's normal Configs folder, the same place the game and Mod Configuration Menu use. Before, your settings could reset to defaults and logs landed in a stray folder in the game folder.
- Your old Matchmaker settings and presets are carried over to the new place the first time you start the game, and nothing already there is overwritten.

## v1.0.1 - 2026-11-30

- Fixed: Every language other than English loads again. The game was skipping those files and showing English.

## Unreleased

- Fixed: Some game copies keep the game in a Game folder, such as Bannerlord Environment Manager instances. In those, settings and logs now go in the copy's own UserData folder, beside the other mods' settings.
- Fixed: Text that was still in English (sort labels, settings, hotkey and filter names, the marriage proposal) is now translated in every language.

## v1.0.0 - 2026-11-14

- Added: A marriage candidate panel on the campaign map, opened by a hotkey you choose and closed with Escape.
- Added: Filters for age, gender, clan leaders, wanderers, your own clan and family, prisoners, minimum skills and minimum relation.
- Added: Search across name, clan, culture and location, six sortable columns, and a Skill button that sorts by five skills in turn.
- Added: Quick filters for marital status and relation that you can flip while the panel is open.
- Added: A detail view for each candidate with clan, culture, location, relation, a color-coded compatibility score and the dowry.
- Added: Meet opens the candidate's Encyclopedia page, and Propose marries you after a confirmation showing the dowry and your gold.
- Added: 35 settings in Mod Configuration Menu, including Show All Heroes, Quick Marriage and Bypass Marriage Restrictions.
- Added: An update notice tells you when a newer version of Matchmaker is out, with a setting to turn it off.
- Added: Support for Bannerlord v1.3.13 through v1.4.8, the Beta branch v1.5.2 and v1.5.7.
