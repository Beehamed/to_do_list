// Get the required elements
document.addEventListener('DOMContentLoaded', () => {
    // Add styles to head
    const styleSheet = document.createElement('style');
    styleSheet.textContent = `
        body {
            min-height: 100vh;
            margin: 0;
            padding: 20px;
            background: linear-gradient(135deg, #ffd6a5 0%, #ffcad4 100%);
            font-family: 'Poppins', 'Segoe UI', sans-serif;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .todo-container {
            background: rgba(255, 255, 255, 0.95);
            border-radius: 15px;
            padding: 25px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.1);
            width: 90%;
            max-width: 500px;
        }

        .todo-header {
            text-align: center;
            color: #544;
            margin-bottom: 20px;
        }

        .todo-input {
            width: 100%;
            padding: 12px;
            border: 2px solid #ffcad4;
            border-radius: 25px;
            margin-bottom: 15px;
            font-size: 16px;
            outline: none;
            box-sizing: border-box;
        }

        .search-input {
            width: 100%;
            padding: 10px;
            border: 2px solid #ffeef2;
            border-radius: 20px;
            margin-bottom: 12px;
            font-size: 14px;
            outline: none;
            box-sizing: border-box;
            background: #fff;
            color: #544;
        }

        .todo-input:focus,
        .search-input:focus {
            border-color: #ffd6a5;
        }

        .add-button {
            background: #ffcad4;
            border: none;
            padding: 12px 25px;
            border-radius: 25px;
            color: #544;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .add-button:hover {
            background: #ffb5c2;
            transform: translateY(-2px);
        }

        .todo-list {
            list-style: none;
            padding: 0;
            margin-top: 20px;
        }

        .todo-item {
            background: #fff;
            padding: 15px;
            border-radius: 10px;
            margin-bottom: 10px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            transition: all 0.3s ease;
            border: 1px solid #ffeef2;
        }

        .todo-item.completed {
            background: #f5f5f5;
            text-decoration: line-through;
            color: #999;
        }

        .delete-button {
            background: #ffd6a5;
            border: none;
            padding: 8px 12px;
            border-radius: 20px;
            color: #544;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .delete-button:hover {
            background: #ffc088;
        }

        @media (max-width: 480px) {
            .todo-container {
                width: 95%;
                padding: 15px;
            }
        }
    `;
    document.head.appendChild(styleSheet);

    // Create and insert search input into the UI (if a container exists, insert there; otherwise into body)
    const container = document.querySelector('.todo-container') || document.body;
    const searchInput = document.createElement('input');
    searchInput.type = 'search';
    searchInput.className = 'search-input';
    searchInput.placeholder = 'Caută task-uri...';
    // Try to insert before the todo list if present, else append at top of container
    const todoList = container.querySelector('.todo-list');
    if (todoList) {
        container.insertBefore(searchInput, todoList);
    } else {
        container.insertBefore(searchInput, container.firstChild);
    }

    // Function: filtrează lista de task-uri pe baza termenului (insensibil la majuscule)
    function handleSearch(event) {
        const term = (event.target.value || '').trim().toLowerCase();
        const items = document.querySelectorAll('.todo-item');
        items.forEach(item => {
            const text = (item.textContent || '').toLowerCase();
            // Dacă termenul e gol sau textul conține termenul, afișează elementul; altfel ascunde-l
            item.style.display = (term === '' || text.includes(term)) ? '' : 'none';
        });
    }

    // Atașează handler-ul la evenimentul de input
    searchInput.addEventListener('input', handleSearch);
});