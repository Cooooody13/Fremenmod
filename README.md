# Fremen 1.9.0 — The garrison

English only. The full mod uses Meitou 0.60.0, code mod API 11. Keep the folder named **Fremen** in Kenshi/mods and enable Fremen.mod. Both paths to the oath and all fifteen Crysknife variants work without a required Workshop mod. Rust and Thread supplies optional clothing. No Workshop models are bundled.

## The oath

Talk to Sahra at Sietch Tabr in the Great Desert. Approach the public tower while at peace with the garrison and without a hostile disguise. Desert patrols may attack neutrals outside town. The former Sand Ninjas are called Fremen. Their Jounin are called Fedaykin. Stilgar and Sahra keep their own names.

* **Water for the sietch.** Choose “I want to join the Fremen without spilling blood.” Carry at least 25 Hashish on the character talking to Sahra. The main inventory and equipped backpack count together. Only the final oath takes payment. Cancelling leaves the cargo untouched.
* **A noble's death.** Your people must take part in killing Lord Nagata in Sho-Battai, Lord Inaba in Stoat, Lord Ohta in Heft, Lady Sanda in Bark, Lord Yoshinaga in Heng or Lady Tsugi in Brink. Return to Sahra and swear the oath. Imprisonment alone does not count.

**Both oaths grant 100 Fremen relation points. While the Fremen count you as an ally, Meitou keeps your United Cities standing at -100.** This includes existing alliances on load. Breaking the alliance stops enforcement and leaves your current standing in place. Your squad remains under your control. Sahra is mortal. The original watchtower is still the faction headquarters.

## On the road

**Skeletons are attacked on sight, even in an allied party and inside Sietch Tabr.** Fremen target the spotted individual. Prosthetic limbs on an organic character and mechanical animals do not trigger this rule. Recruited companions stay under player control.

To request a free escort, send a non-Skeleton ally to the leader of a roaming Fremen or Fedaykin patrol. Talk when the leader is out of combat and available. Choose “Walk with us. We could use another pair of eyes.” The squad follows and protects that traveller for 24 in-game hours, then resumes patrol.

Fremen and Fedaykin have new greetings, stories and warnings. Between 05:00 and 08:00, a travelling party member in Skimsands or Spine Canyon can comment on the sunrise once per game day. Combat interrupts the moment.

## Sietch Tabr

The settlement keeps its original location in the Great Desert. The new buildings are standard Kenshi structures. The two new buildings are in zone 35.19. The original watchtower uses its existing position and the vanilla Thieves interior. A small state override supplies this interior when a save has no layout.

* **The Last Drop** is the round Outpost s-III west of the tower. Speak to the Fremen Barkeep and choose “What are you serving?” The stock uses the United Cities big bar lists, including food, drinks and wanted posters. First aid supplies and Hashish are also available. Beds can be rented. The bar is open around the clock.
* **Sietch Outfitters** occupies a Storm House. Speak to the Fremen Outfitter and choose “Show me your gear.” With the installed Rust and Thread modules the stock draws from Dust Veil, Buried, Breathing Pipe Wrap, Sandskin, Belly Crawl Trousers, Sandpipe Blade and Sandpipe Katana. The outfitter opens at 06:00, locks up at 23:00 and sleeps in the shop. Both traders keep their wares in the furniture inside their shops. Stock varies at each daily restock. Without the optional modules the shop has basic Kenshi clothes alongside Crysknives.
* The in-game names of the leader, settlement, bounty poster and quest references are updated. The original character record, sex, stats, bounty and world-state links are preserved.

Both shopkeepers carry two Catun No.1 Crysknives. If you have already visited the tower, allow the town to load before looking for the traders. Meitou can add missing merchants to the existing Fremen garrison. It skips replacement towns and occupied premises.

## Life in the sietch

Meitou adds three Fremen and two Fedaykin as local residents, plus a unique swordsman named Jamis. The morning patrol passes through the three buildings. During the day the residents, including Stilgar and Sahra, can rest in the bar or the tower. Beds in the tower and inn are used at night. Combat, wounds and occupancy can interrupt these routines.

Jamis spawns as a male Scorchlander with short black hair, a beard, no headgear and two Catun No.3 Crysknives. His melee skills start in the low twenties. Existing versions of Jamis keep their saved appearance, equipment and progress.

Ask Jamis about his boots. His answers depend on what you ask and whose story you believe. Some mistakes can be put right. Others lead to a fight, and nearby allies may intervene. He can join for free during the first conversation, without an alliance, a journey, a payment or supplies. If he has already joined or died, this update leaves his history intact.

The watchtower's display stand and storage contain Fremen equipment. At first stocking, locked containers get better clothing and Mk I through Edge Type 1 blades. Open containers get worn gear. A handwritten scrap about the Mahdi is hidden among the supplies. These additions use free space and are tracked in the save. They are separate from daily shop refills.

## Trade at Sietch Tabr

Each merchant starts with 25,000 cats. Purchases increase that merchant's cash and sales reduce it. The two purses reset separately when goods are replenished every 24 game hours. Previously generated stock may need one refresh.

* Both shops accept contraband and stolen merchandise. Hashish is sold by the bar. Theft, trespassing and laws outside the Sietch are unchanged.
* When the player's faction is allied with the Fremen, both merchants charge half and pay half. Odd totals round up to a whole cat. The modifier is local to these two shops.
* Water and Water Jug show **(+500%)** next to their prices. This adds five times the base price to the original price. Water costs 150 cats, or 75 for an ally. The other local rates follow United Cities pricing. The bracketed rate describes the town, and the amount in cats includes the alliance discount. See Trade.md for details.
* The armourer offers seven Crysknife grades from Old Refitted Blade to Mk III. Space, existing stock and purchases can affect availability. The shop never generates Meitou blades. Keep six consecutive horizontal squares free to buy one.
* The regular shop inventory, dialogue and price filters are implemented with the [Meitou code mod hooks](https://github.com/VlcekM/MeitouClient/wiki/Code-mod-hooks). Use Meitou for the complete economy.

## Crysknives

Each Fremen NPC carries a matching pair in the two back rows, including two Meitou blades for Stilgar. The Nitoryu faction opt-in is set, and the Crysknife is permitted as a paired weapon. Nitoryu handles combat and animation. This mod does not override its global settings or add weapons to the player squad.

Each quality has its own blade, scabbard, sheathed weapon and finish. The models use Kenshi's katana skill, a reach of 18 and six inventory squares. Their cutting damage is 5% to 12.8% higher than a Wakizashi of equal grade. Normal prices are based on the full-length Katana with a 10% premium before rounding. See [the price and stat tables](Trade.md). The regular and elite bands are design choices. A patrol can contain repeated grades.

| Carrier | Grade |
| --- | --- |
| Fremen | Rusted Junk through Catun No.3 |
| Fedaykin | Mk I through Edge Type 3 |
| Sahra and Jamis | Catun No.3 |
| Stilgar | Meitou by Cross |

The weapon replaces the Sand Ninja melee and crossbow loadouts. Other factions keep their own weapons. With the optional Rust and Thread Bandits items present, Sahra wears Dust Veil, Buried, Sandskin and Belly Crawl Trousers. Otherwise she uses base-game clothing. Unmodified Kenshi can run the noble route. Use Meitou for delivery, dynamic equipment and the conversion of existing NPCs.

## Succession at Sietch Tabr

Chani serves as Stilgar’s right hand from the first time the Fremen tower loads. She is a unique female Scorchlander with two Fedaykin, two Edge Type 3 crysknives and combat training comparable to Stilgar’s. Speak to her before and after his death. If Chani dies first, Stilgar stays in command. Capture alone cannot trigger the occupation.

Witnesses can raise the alarm over theft or abduction. Carrying Stilgar or Chani through the Sietch in view of the guards can provoke an attack even if the original pickup went unseen.

If both commanders die, leave the region with the whole party. Once the area unloads, the United Cities can send a samurai garrison. The ordinary Sand Ninja cell stops spawning during this occupation. Rare Fedaykin patrols can still spawn. A samurai captain holds the tower and a sergeant occupies the former shop in the Storm House. The troops use the existing interiors. They hunt local Fremen survivors on sight and can execute downed defenders at close range. Recruited companions, prisoners and carried characters are excluded from this sweep. The round building remains a public UC bar day and night. Normal UC hostility still applies, including the penalty for taking the Fremen oath. Town takeover restrictions, player ownership, another town version and external holds take precedence. No player kill credit is required.

## World mod compatibility

* Dustlife recognises the change of owner. Supply Lines switches to United Cities trade culture and keeps the local stock. Its supply adjustments can affect actual quotes.
* KUO Standalone has its own siege rules. Fremen yields the military takeover to KUO when its control marker is present. Only the data load was checked with KUO. It was disabled in the active gameplay tests.
* Stoat retains its native and third-party outcomes. Inaba's death already selects a damaged United Cities version while Tengu lives in the tested world. Fremen does not redirect that branch, force a siege or add a military bonus for taking Stoat.
* For the full feature set, enable Fremen after the Rust and Thread modules. Use the complete Fremen directory, including its mesh files and code assembly. No additional Workshop assets are included.

## Existing games

Keep a pre-upgrade save. On activation the mod recognises standard Rust and Thread Sand Ninja weapons and Sahra's old Ninja Blade on living, free Fremen NPCs. It exchanges equipped weapons for a matching pair of Crysknives. A single blade from version 1.2 receives a partner of its grade. The new pairs are tagged to avoid replenishing one lost blade. It also exchanges Sahra's original outfit when her complete old kit and the optional clothing are present. It skips player characters, loose loot and empty weapon slots. An altered loadout may be left unchanged. No save is rewritten by the installer. In-game changes persist when you save.

If the town has already fallen or an older save never generated Sahra, try a new game for comparison. To roll back, restore the previous Fremen folder and a save made before 1.9.0. Disabling the mod cannot restore items already exchanged in a saved world.

## Checks and limitations

The development checks use the Forgotten Construction Set reader, Blender 5.3 with Lucius Kenshi IO, and Meitou's headless tools. The active profile contained 20 mods, including Nitoryu, Dustlife and Supply Lines. A second data check placed Fremen last. The official editor restores the old Sand Ninja names if Bandits loads after Fremen. All 192 static records, weapon grades and six noble world-state links were checked. The load report has zero unresolved references and 67 pre-existing missing overrides for Reactive World in Rust and Thread - Weapons. The installer left all other mods unchanged.

Use single player. Repeated headless tests near the occupied Fremen tower showed differences in Meitou's AggroSystem even in a peaceful control run. A second test using an existing character did not reproduce the theft response. The neutral visitor check confirmed access to the UC bartender dialogue. A full transaction at that bar remains unverified. See Checks.txt in the repository.

The gallery uses Blender lighting. The in-game likeness of Jamis, the graphical client's lighting, animation fit on every race, multiplayer, every possible town takeover and six live noble kills have not been tested.

## Development

- Run `node build.cjs` to rebuild Fremen.mod and the zone override from the assets and grades.json. Run `./verify.ps1` on Windows with Kenshi installed to check the records.
- Run `./compile.ps1` in PowerShell 7.6 to compile the release DLL against Meitou. See [Writing code mods](https://github.com/VlcekM/MeitouClient/wiki/Writing-code-mods).
- `./compile.ps1 -Test` produces a separate test module in .test/Fremen. Only run it through mod-check on a disposable copy. It creates test characters and supplies. Never install it as the release.
- Run forge.py from Blender's background mode with the Kenshi exporter enabled to regenerate the fifteen grades and packed blend file. Run meshcheck.py to round-trip all 45 mesh files. The editable file contains three named objects per grade, with only the bare blades visible initially.
