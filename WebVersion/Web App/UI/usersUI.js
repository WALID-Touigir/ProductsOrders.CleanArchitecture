


function renderHeader(headerContainer, data)
{
    headerContainer.innerHTML = "";

  function createCard(title, value, iconSVG = "", valueColor = "#111") {
    const card = document.createElement("div");
    card.className = "stat-card";

    const t = document.createElement("div");
    t.className = "users-card-title";
    t.textContent = title;
    
    const svgContainner = document.createElement("div");
    svgContainner.innerHTML = iconSVG;
    svgContainner.classList.add("users-icon");


    const v = document.createElement("div");
    v.className = "card-value";
    v.textContent = value;
    v.style.color = valueColor;

    const iconValueContainer = document.createElement("div");
    iconValueContainer.appendChild(svgContainner);
    iconValueContainer.appendChild(v);
    iconValueContainer.classList.add("iconValueContainer");

    card.appendChild(t);
    card.appendChild(iconValueContainer);

    return card;
  }

  const wrapper = document.createElement("div");
  wrapper.className = "users-header-wrapper";

  // TOP SECTION
  const top = document.createElement("div");
  top.className = "users-header-top";

  const title = document.createElement("h2");
  title.className = "header-title";
  title.textContent = "Users Directory";

  const subtitle = document.createElement("p");
  subtitle.className = "header-subtitle";
  subtitle.textContent ="View and manage system access permissions across the organization.";

  top.appendChild(title);
  top.appendChild(subtitle);
  

  // CARDS ROW
  const cardsRow = document.createElement("div");
  cardsRow.className = "cards-row";


  let totalUsersIcon = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" width="100%" height="100%">
  <circle cx="256" cy="256" r="240" fill="#EBF2FE" />
  
  <g fill="#4AA0F7">
    <circle cx="160" cy="230" r="45" />
    <path d="M90,345 C90,300 120,280 160,280 C175,280 190,285 200,295 C182,312 172,335 172,360 L90,360 C90,360 90,350 90,345 Z" />
  </g>
  
  <g fill="#4AA0F7">
    <circle cx="352" cy="230" r="45" />
    <path d="M422,345 C422,300 392,280 352,280 C337,280 322,285 312,295 C330,312 340,335 340,360 L422,360 C422,360 422,350 422,345 Z" />
  </g>
  
  <g fill="#1D75EC">
    <circle cx="256" cy="200" r="55" />
    <path d="M170,360 C170,295 205,270 256,270 C307,270 342,295 342,360 C342,372 332,380 320,380 L192,380 C180,380 170,372 170,360 Z" />
  </g>
</svg>
`;
  let adminsIcon = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" width="100%" height="100%">
  <!-- Light Green Circular Background -->
  <circle cx="256" cy="256" r="240" fill="#E8F8F0" />
  
  <!-- User Head -->
  <circle cx="240" cy="180" r="60" fill="#22C55E" />
  
  <!-- User Body / Torso -->
  <path d="M140,360 C140,290 180,260 250,260 C275,260 295,268 310,280 C295,305 290,335 295,360 L140,360 Z" fill="#22C55E" />
  
  <!-- Shield Background -->
  <path d="M300,290 C300,260 360,250 360,250 C360,250 420,260 420,290 C420,350 360,390 360,390 C360,390 300,350 300,290 Z" fill="#22C55E" />
  
  <!-- Star inside the Shield -->
  <polygon points="360,285 365,300 380,300 368,310 372,325 360,315 348,325 352,310 340,300 355,300" fill="#E8F8F0" />
</svg>
    `;
  let customersIcon = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" width="100%" height="100%">
    <!-- Light Orange Circular Background -->
    <circle cx="256" cy="256" r="240" fill="#FFF2E0" />
    
    <!-- User Head -->
    <circle cx="230" cy="180" r="60" fill="#F99726" />
    
    <!-- User Body / Torso -->
    <path d="M130,360 C130,285 175,255 245,255 C275,255 298,265 312,282 C295,302 288,330 292,360 L130,360 Z" fill="#F99726" />
    
    <!-- Shopping Cart Group -->
    <g fill="#F99726">
        <!-- Cart Basket and Handle -->
        <path d="M305,270 C298,270 295,275 295,282 C295,290 300,292 308,292 L320,292 L338,352 C340,358 345,362 352,362 L418,362 C425,362 430,358 432,352 L444,302 C446,295 442,290 435,290 L335,290 L328,272 C325,268 320,270 315,270 Z" />
        
        <!-- Left Wheel -->
        <circle cx="355" cy="382" r="14" />
        
        <!-- Right Wheel -->
        <circle cx="415" cy="382" r="14" />
    </g>
    </svg>
    `;

  const totalUsers = createCard("TOTAL USERS",data.totalUsers,totalUsersIcon,"#1d4ed8");

  const adminUsers = createCard("ADMIN USERS",data.adminUsers,adminsIcon,  "#16a34a");

  const customerUsers = createCard("CUSTOMER USERS",data.customerUsers,customersIcon, "#FFA500");
  

  cardsRow.appendChild(totalUsers);
  cardsRow.appendChild(adminUsers);
  cardsRow.appendChild(customerUsers);
  

  wrapper.appendChild(top);
  wrapper.appendChild(cardsRow);
  

  headerContainer.appendChild(wrapper);
}

function renderTable(container, users) {

    let currentFilter = "all";

    const wrapper = document.createElement("div");
    wrapper.classList.add("users-table-wrapper");

    // Filter Bar
    const filterBar = document.createElement("div");
    filterBar.classList.add("table-filters");

    const filters = [
        { label: "All", value: "all" },
        { label: "Admins", value: "admin" },
        { label: "Customers", value: "customer" }
    ];

    const table = document.createElement("table");
    table.classList.add("users-table");

    const columns = [
        { key: "id", label: "User ID" },
        { key: "userName", label: "User Name" },
        { key: "role", label: "Role" }
    ];

    const thead = document.createElement("thead");
    const headerRow = document.createElement("tr");

    columns.forEach(col => {
        const th = document.createElement("th");
        th.textContent = col.label;
        headerRow.appendChild(th);
    });

    thead.appendChild(headerRow);
    table.appendChild(thead);

    const tbody = document.createElement("tbody");
    table.appendChild(tbody);

    function renderRows() {
        tbody.replaceChildren();

        const filteredUsers = currentFilter === "all"
                ? users
                : users.filter(
                      u => u.role.toLowerCase() === currentFilter
                  );

        filteredUsers.forEach(user => {
            const tr = document.createElement("tr");

            columns.forEach(col => {
                const td = document.createElement("td");

                if (col.key === "role") {
                    const badge = document.createElement("span");

                    badge.classList.add(
                        "role-badge",
                        user.role.toLowerCase()
                    );

                    badge.textContent = user.role;
                    td.appendChild(badge);
                } else {
                    td.textContent = user[col.key] ?? "";
                }

                tr.appendChild(td);
            });

            tbody.appendChild(tr);
        });
    }

    filters.forEach(filter => {
        const btn = document.createElement("button");

        btn.type = "button";
        btn.textContent = filter.label;
        btn.classList.add("filter-btn");

        if (filter.value === currentFilter) {
            btn.classList.add("active");
        }

        btn.addEventListener("click", () => {
            currentFilter = filter.value;

            filterBar.querySelectorAll(".filter-btn")
                .forEach(b => b.classList.remove("active"));

            btn.classList.add("active");

            renderRows();
        });

        filterBar.appendChild(btn);
    });

    renderRows();

    wrapper.appendChild(filterBar);
    wrapper.appendChild(table);
    container.appendChild(wrapper);
}

export {renderTable, renderHeader}