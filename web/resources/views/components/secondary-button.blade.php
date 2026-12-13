<button {{ $attributes->merge(['type' => 'button', 'class' => 'inline-flex items-center px-4 py-2 bg-accent-100 dark:bg-primary-800 border border-accent-400 dark:border-primary-700 rounded-md font-semibold text-xs text-primary-700 dark:text-accent-100 uppercase tracking-widest shadow-sm hover:bg-accent-200 dark:hover:bg-primary-700 focus:outline-none focus:ring-2 focus:ring-accent-500 focus:ring-offset-2 dark:focus:ring-offset-primary-900 disabled:opacity-25 transition ease-in-out duration-150']) }}>
    {{ $slot }}
</button>
