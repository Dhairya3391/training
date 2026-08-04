# Project scope - 30/07

Project 6: Developer Contribution & 360° Appraisal Portal.

## what it does

At quarterly appraisal, devs struggle to remember what they worked on all year.
So this tool captures contributions as they happen (tagged and timestamped into
the right quarter) and collects reviews from across the company hierarchy, then
produces a per-developer appraisal report for each quarter.

## core entities

- employee: self-referential, each row points to its manager, with role
  (jr dev, sr dev, team lead, asst pl, pl, architect)
- contribution: developer, type, effort, date (auto-assigned to a quarter),
  evidence link
- review: from-user, to-user, direction upward/downward/peer, comment, rating,
  period
- review period: quarter, lock state
- user & role: auth on top of the hierarchy

## backend challenge

- review eligibility follows collaboration, not the org tree. a jr who was helped
  by a sr can review that sr (upward feedback), while role decides who can see
  reviews and how they are weighted.
- timestamp contributions into the correct quarter, period reports from indexed
  dates.
- aggregate self-contributions + upward/downward/peer reviews into one report
  (heavy joins).

## gui expectation

- devextreme treeview org chart
- contributions/reviews datagrid with server-side filter by period
- review entry form
- per-developer appraisal summary

## stack

Only the training stack, nothing extra:
mysql, c#, html/css/bootstrap/js/jquery, devextreme (jquery),
.net framework api, .net core minimal api.
