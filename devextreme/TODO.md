# DevExtreme — Training TODO

Module focus: the widget layer of the portal — org chart TreeView, DataGrid for
contributions/reviews with server-side filtering, editors for the entry forms,
and popups/toasts/loaders for UX.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~145 final).

## Day plan (suggested, ~145 WH)

| Days | Focus |
| ------ | ------- |
| 1–2 | Basics of DevExtreme + widget basics, NuGet install (4 WH) |
| 3–6 | Editors overview + validation + session-store demo (35 WH) |
| 7–8 | Data Layer — ArrayStore, CustomStore, DataSource, LocalStore, Query (10 WH) |
| 9–16 | DataGrid — binding, paging, editing, grouping, filtering, sorting, selection (30 WH) |
| 17–21 | DataGrid — columns, state, templates, summaries, master-detail, export, adaptability (34 WH) |
| 22 | DataGrid demo + test with API calling (12 WH) |
| 23–24 | Navigation — Menu, TreeView (5 WH) |
| 25–26 | Dialogues & Notification — LoadIndicator, LoadPanel, Popup, Popover, Toast (6 WH) |
| 27 | Test — menu/popup/popover form/toast/loader demo (8 WH) |

## Topics

### 1. Basics of DevExtreme — Full (4 WH)

- [ ] Introduction to DevExtreme (docs)
- [ ] Installation — NuGet Package
- [ ] Widget Basics (jQuery)
  - [ ] Create and configure a widget
  - [ ] Get a widget instance
  - [ ] Get and set options
  - [ ] Call methods
  - [ ] Handle events
  - [ ] Destroy a widget

### 2. Editors — Overview — Full (35 WH + 3 WH test)

- [ ] Check Box
- [ ] Date Box
- [ ] Drop Down Box
- [ ] Number Box
- [ ] Select Box
  - [ ] Overview
  - [ ] Search and Editing
  - [ ] Grouped Items
- [ ] Text Area
- [ ] Text Box
- [ ] Button
- [ ] File Uploader
- [ ] Validation
- [ ] Radio Group
- [ ] TEST — demo using all controls above, saving data to session store

### 3. Data Layer (10 WH)

- [ ] ArrayStore — Full
- [ ] CustomStore — Full
- [ ] DataSource — Full
- [ ] LocalStore — Basic
- [ ] Query — Basic (filter)

### 4. DataGrid (52 WH)

- [ ] Data Binding (1 WH)
  - [ ] Simple Array
  - [ ] Ajax Request
- [ ] Paging and Scrolling — Basic (2 WH)
  - [ ] Record Paging
  - [ ] Virtual Scrolling
  - [ ] Infinite Scrolling
- [ ] Editing — Full (8 WH)
  - [ ] Row Editing & Editing Events
  - [ ] Batch Editing
  - [ ] Cell Editing
  - [ ] Form Editing
  - [ ] Popup Editing
  - [ ] Data Validation
  - [ ] Cascading Lookups
- [ ] Grouping — Full (2 WH)
  - [ ] Record Grouping
- [ ] Filtering — Full (3 WH)
  - [ ] Filtering
  - [ ] Filter Panel
- [ ] Sorting — Basic (2 WH)
  - [ ] Multiple Sorting
- [ ] Selection — Full (2 WH)
  - [ ] Row Selection
  - [ ] Multiple Record Selection Modes
- [ ] Columns — Basic (10 WH)
  - [ ] Column Customization
  - [ ] Columns based on a Data Source
  - [ ] Multi-Row Headers
  - [ ] Column Resizing
  - [ ] Command Column Customization
- [ ] State Persistence — Basic (2 WH)
- [ ] Appearance (1 WH)
- [ ] Templates — Full (6 WH)
  - [ ] Column Template — Basic
  - [ ] Row Template — Basic
  - [ ] Cell Customization — Full
  - [ ] Toolbar Customization — Full
- [ ] Data Summaries — Full (5 WH)
  - [ ] Grid Summaries
  - [ ] Group Summaries
  - [ ] Custom Summaries
- [ ] Master-Detail — Full (2 WH)
  - [ ] Master-Detail View
- [ ] Export (2 WH)
- [ ] Adaptability — Basic (4 WH)
  - [ ] Grid Adaptability Overview
  - [ ] Columns Hiding Priority
- [ ] Demo — Custom Store and concept of DataGrid (4 WH)
- [ ] TEST — demo containing all topics above + API calling (8 WH)

### 5. Navigation (5 WH)

- [ ] Overview
- [ ] Menu
- [ ] TreeView

### 6. Dialogues & Notification (6 WH + 8 WH test)

- [ ] Overview
- [ ] Load Indicator
- [ ] Load Panel
- [ ] Popup
- [ ] Popover
- [ ] Toast
- [ ] TEST — prepare a menu; clicking menu opens popup/popover; popup/popover
      contains a form to save data; toast after save; loader for processing

## Link to project

- [ ] **TreeView** org chart from the self-referential employee data
- [ ] **DataGrid** for contributions with server-side filtering by review period
- [ ] **DataGrid** for reviews (direction: upward/downward/peer)
- [ ] **Review-entry form** using editors + validation
- [ ] **Appraisal summary** using summaries/grouping per developer per quarter
- [ ] Popup + Toast feedback on save actions
