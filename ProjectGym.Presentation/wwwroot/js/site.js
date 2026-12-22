(() => {
    const translations = {
        'nav.home': ['Home', 'الرئيسية'],
        'nav.dashboard': ['Dashboard', 'لوحة التحكم'],
        'nav.members': ['Members', 'الأعضاء'],
        'nav.trainers': ['Trainers', 'المدربون'],
        'nav.sessions': ['Sessions', 'الحصص'],
        'nav.plans': ['Plans', 'الخطط'],
        'nav.memberships': ['Memberships', 'الاشتراكات'],
        'nav.schedule': ['Session Schedule', 'جدول الحصص'],
        'nav.adminAccounts': ['Admin Accounts', 'حسابات المشرفين'],
        'nav.logout': ['Logout', 'تسجيل الخروج'],
        'settings.title': ['Settings', 'الإعدادات'],
        'settings.language': ['Language', 'اللغة'],
        'settings.appearance': ['Appearance', 'المظهر'],
        'settings.light': ['Light', 'فاتح'],
        'settings.dark': ['Dark', 'داكن'],
        'language.arabic': ['Arabic', 'العربية'],
        'dashboard.title': ['Dashboard', 'لوحة التحكم'],
        'dashboard.subtitle': ['Your gym at a glance.', 'نظرة سريعة على نشاط النادي.'],
        'dashboard.addUser': ['Add User', 'إضافة مستخدم'],
        'dashboard.addAdmin': ['Add Admin', 'إضافة مشرف'],
        'dashboard.totalMembers': ['Total Members', 'إجمالي الأعضاء'],
        'dashboard.activeMembers': ['Active Members', 'الأعضاء النشطون'],
        'dashboard.upcomingSessions': ['Upcoming Sessions', 'الحصص القادمة'],
        'dashboard.viewMembers': ['View members', 'عرض الأعضاء'],
        'dashboard.viewMemberships': ['View memberships', 'عرض الاشتراكات'],
        'dashboard.viewTrainers': ['View trainers', 'عرض المدربين'],
        'dashboard.openSchedule': ['Open schedule', 'فتح الجدول'],
        'dashboard.quickActions': ['Quick actions', 'إجراءات سريعة'],
        'dashboard.commonTasks': ['Common tasks for your gym.', 'مهام شائعة لإدارة النادي.'],
        'dashboard.addMember': ['Add Member', 'إضافة عضو'],
        'dashboard.addMembership': ['Add Membership', 'إضافة اشتراك'],
        'dashboard.addSession': ['Add Session', 'إضافة حصة'],
        'dashboard.viewPlans': ['View Plans', 'عرض الخطط'],
        'dashboard.sessionOverview': ['Session overview', 'ملخص الحصص'],
        'dashboard.currentActivity': ['Current session activity.', 'حالة الحصص الحالية.'],
        'dashboard.ongoing': ['Ongoing sessions', 'الحصص الجارية'],
        'dashboard.completed': ['Completed sessions', 'الحصص المكتملة'],
        'dashboard.adminAccounts': ['Admin Accounts', 'حسابات المشرفين'],
        'dashboard.userAccounts': ['User Accounts', 'حسابات المستخدمين'],
        'dashboard.manageAdmin': ['Manage administrator access.', 'إدارة صلاحيات المشرفين.'],
        'dashboard.userAccess': ['Accounts with access to view plans.', 'حسابات يمكنها استعراض الخطط.'],
        'dashboard.viewAll': ['View all', 'عرض الكل'],
        'dashboard.auditLogs': ['Audit Logs', 'سجل العمليات'],
        'dashboard.noAdmins': ['No admin accounts found.', 'لا توجد حسابات مشرفين.'],
        'dashboard.noUsers': ['No user accounts found.', 'لا توجد حسابات مستخدمين.'],
        'dashboard.name': ['Name', 'الاسم'],
        'dashboard.email': ['Email', 'البريد الإلكتروني'],
        'dashboard.status': ['Status', 'الحالة'],
        'dashboard.action': ['Action', 'الإجراء'],
        'dashboard.active': ['Active', 'نشط'],
        'dashboard.deactivated': ['Deactivated', 'معطّل'],
        'home.getStarted': ['Get Started', 'ابدأ الآن'],
        'home.exploreMore': ['Explore More', 'اكتشف المزيد'],
        'home.brand': ['POWER FITNESS', 'باور فيتنس'],
        'home.heroStart': ['Your body can', 'جسمك يستطيع'],
        'home.heroMiddle': ['stand almost', 'تحمّل تقريبًا'],
        'home.heroEnd': ['anything', 'أي شيء'],
        'home.description': [
            "It's your mind that needs convincing. Push past your limits, stay committed, and watch as your body transform into powerhouse of strength and resilience. Start your journey today & truly capable of!",
            'التغيير يبدأ من عقلك. تجاوز حدودك، وواصل التزامك، وشاهد جسمك يكتسب القوة والقدرة على التحمّل. ابدأ رحلتك اليوم واكتشف إمكانياتك.'
        ],
        'home.totalMembers': ['Total Members', 'إجمالي الأعضاء'],
        'home.activeMembers': ['Active Members', 'الأعضاء النشطون'],
        'home.upcomingSessions': ['Upcoming Sessions', 'الحصص القادمة'],
        'home.ongoingSessions': ['Ongoing Sessions', 'الحصص الجارية'],
        'home.completedSessions': ['Completed Sessions', 'الحصص المكتملة'],
        'trainers.title': ['Our Trainers', 'مدربونا'],
        'trainers.subtitle': ['Professional fitness instructors', 'مدربون محترفون للياقة البدنية'],
        'trainers.add': ['Add Trainer', 'إضافة مدرب'],
        'trainers.import': ['Import from Excel', 'استيراد من إكسل'],
        'trainers.view': ['View', 'عرض'],
        'plans.title': ['Plans', 'الخطط'],
        'audit.title': ['Audit Logs', 'سجل العمليات'],
        'audit.eyebrow': ['SYSTEM ACTIVITY', 'نشاط النظام'],
        'audit.subtitle': ['Review important changes, account activity, and failed operations.', 'راجع التغييرات المهمة وأنشطة الحسابات والعمليات التي فشلت.'],
        'audit.search': ['Search activity', 'ابحث في النشاط'],
        'audit.searchPlaceholder': ['For example: member, email, delete...', 'مثال: عضو، بريد إلكتروني، حذف...'],
        'audit.level': ['Log level', 'مستوى السجل'],
        'audit.all': ['All levels', 'كل المستويات'],
        'audit.information': ['Information', 'معلومة'],
        'audit.warning': ['Warning', 'تحذير'],
        'audit.error': ['Error', 'خطأ'],
        'audit.critical': ['Critical', 'حرج'],
        'audit.searchButton': ['Search', 'بحث'],
        'audit.clear': ['Clear search', 'مسح البحث'],
        'audit.results': ['Results:', 'النتائج:'],
        'audit.latest': ['Showing up to the latest 300 events', 'يتم عرض أحدث 300 عملية كحد أقصى'],
        'audit.empty': ['No activity matches your search.', 'لا توجد عمليات مطابقة للبحث.'],
        'audit.details': ['View technical details', 'عرض التفاصيل التقنية'],
        'workouts.eyebrow': ['TRAIN WITH PURPOSE', 'تمرّن بهدف'],
        'workouts.title': ['Workouts', 'التمارين'],
        'workouts.subtitle': ['Find your next challenge and keep your momentum going.', 'اكتشف تحديك القادم وحافظ على حماسك.'],
        'workouts.strengthTag': ['01 / STRENGTH', '٠١ / القوة'],
        'workouts.strengthTitle': ['Build your strength', 'ابنِ قوتك'],
        'workouts.strengthText': ['Train with purpose, improve your form, and get stronger with every session.', 'تمرّن بهدف، وحسّن أداءك، واكتسب قوة أكبر مع كل حصة.'],
        'workouts.coachingTag': ['02 / COACHING', '٠٢ / التدريب'],
        'workouts.coachingTitle': ['Move with confidence', 'تحرّك بثقة'],
        'workouts.coachingText': ['Get guidance from experienced trainers and make every movement count.', 'استفد من خبرة المدربين واجعل لكل حركة أثرًا.'],
        'workouts.conditioningTag': ['03 / CONDITIONING', '٠٣ / اللياقة'],
        'workouts.conditioningTitle': ['Push your limits', 'تجاوز حدودك'],
        'workouts.conditioningText': ['Build endurance and keep progressing with workouts designed to challenge you.', 'طوّر قدرتك على التحمّل وواصل التقدم بتمارين تتحداك.'],
        'workouts.teamTag': ['04 / COMMUNITY', '٠٤ / المجتمع'],
        'workouts.teamTitle': ['Train as a team', 'تمرّنوا كفريق'],
        'workouts.teamText': ['Share the energy, stay motivated, and make progress together.', 'تشاركوا الحماس، وحافظوا على نشاطكم، وتقدموا معًا.'],
        'workouts.guidanceTag': ['05 / GUIDANCE', '٠٥ / التوجيه'],
        'workouts.guidanceTitle': ['Learn every movement', 'أتقن كل حركة'],
        'workouts.guidanceText': ['Build good habits with clear guidance from our coaching team.', 'كوّن عادات جيدة بإرشاد واضح من فريق التدريب.'],
        'workouts.progressTag': ['06 / PROGRESS', '٠٦ / التقدم'],
        'workouts.progressTitle': ['Keep moving forward', 'واصل التقدم'],
        'workouts.progressText': ['Find a routine you enjoy and make each workout count.', 'اختر روتينًا تستمتع به واجعل لكل تمرين أثرًا.'],
        'workouts.explore': ['Explore trainers', 'اكتشف المدربين']
    };

    const setLanguage = language => {
        const isArabic = language === 'ar';
        document.documentElement.lang = isArabic ? 'ar' : 'en';
        document.documentElement.dir = isArabic ? 'rtl' : 'ltr';
        localStorage.setItem('gym-language', language);
        document.querySelectorAll('[data-i18n]').forEach(element => {
            const value = translations[element.dataset.i18n];
            if (value) element.textContent = value[isArabic ? 1 : 0];
        });
        document.querySelectorAll('[data-language="ar"]').forEach(button => {
            button.textContent = isArabic ? 'العربية' : 'Arabic';
        });
        translateStaticText(isArabic);
        document.querySelectorAll('[data-language]').forEach(button => {
            button.classList.toggle('active', button.dataset.language === language);
            button.setAttribute('aria-pressed', button.dataset.language === language ? 'true' : 'false');
        });
    };

    const translateStaticText = isArabic => {
        const byEnglish = new Map(Object.values(translations).map(([english, arabic]) => [english, arabic]));
        const byArabic = new Map(Object.values(translations).map(([english, arabic]) => [arabic, english]));
        const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
        while (walker.nextNode()) {
            const node = walker.currentNode;
            if (node.parentElement?.closest('[data-i18n],script,style')) continue;
            const original = node.__gymOriginalText ?? node.nodeValue;
            node.__gymOriginalText = original;
            const trimmed = original.trim();
            const translated = isArabic ? byEnglish.get(trimmed) : byArabic.get(trimmed);
            if (translated) {
                const start = original.match(/^\s*/)?.[0] ?? '';
                const end = original.match(/\s*$/)?.[0] ?? '';
                node.nodeValue = `${start}${translated}${end}`;
            } else if (!isArabic) {
                node.nodeValue = original;
            }
        }
        document.querySelectorAll('[placeholder],[title],[aria-label]').forEach(element => {
            for (const attribute of ['placeholder', 'title', 'aria-label']) {
                if (!element.hasAttribute(attribute)) continue;
                const original = element.dataset[`gymOriginal${attribute.replace('-', '')}`] ?? element.getAttribute(attribute);
                element.dataset[`gymOriginal${attribute.replace('-', '')}`] = original;
                const translated = isArabic ? byEnglish.get(original.trim()) : byArabic.get(original.trim());
                element.setAttribute(attribute, translated ?? original);
            }
        });
    };

    const setTheme = theme => {
        const selectedTheme = theme === 'dark' ? 'dark' : 'light';
        document.documentElement.dataset.theme = selectedTheme;
        document.documentElement.dataset.bsTheme = selectedTheme;
        document.documentElement.style.colorScheme = selectedTheme;
        document.body?.classList.toggle('theme-dark', selectedTheme === 'dark');
        document.body?.classList.toggle('theme-light', selectedTheme === 'light');
        localStorage.setItem('gym-theme', selectedTheme);
        document.querySelectorAll('[data-theme-src-light][data-theme-src-dark]').forEach(image => {
            image.src = selectedTheme === 'dark' ? image.dataset.themeSrcDark : image.dataset.themeSrcLight;
        });
        document.querySelectorAll('[data-theme-choice]').forEach(button => {
            const isSelected = button.dataset.themeChoice === selectedTheme;
            button.classList.toggle('active', isSelected);
            button.setAttribute('aria-pressed', isSelected ? 'true' : 'false');
        });
    };

    document.addEventListener('DOMContentLoaded', () => {
        setLanguage(localStorage.getItem('gym-language') || 'en');
        setTheme(localStorage.getItem('gym-theme') || 'light');

        document.querySelectorAll('[data-language]').forEach(button => {
            button.addEventListener('click', () => setLanguage(button.dataset.language));
        });
    });

    document.addEventListener('click', event => {
        const themeButton = event.target.closest('[data-theme-choice]');
        if (themeButton) {
            event.preventDefault();
            setTheme(themeButton.dataset.themeChoice);
        }
    });
})();
